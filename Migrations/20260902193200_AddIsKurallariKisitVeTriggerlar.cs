using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BarinakYonetimSistemi.Migrations
{
    /// <summary>
    /// Bu migration şema değil, İŞ KURALI ekler. Kuralların tamamı veritabanı seviyesinde
    /// zorlanır; yani uygulama katmanı atlansa bile (SSMS'ten doğrudan INSERT/UPDATE) geçerlidir.
    ///
    /// İki teknik önkoşul:
    ///
    /// 1) QUOTED_IDENTIFIER: Animals ve AdoptionRequests tablolarında filtered index bulunduğu
    ///    için bu tablolara DML yapan her nesnenin QUOTED_IDENTIFIER ON ile oluşturulması
    ///    ZORUNLUDUR; aksi halde çalışma zamanında "Msg 1934 ... QUOTED_IDENTIFIER" alınır.
    ///    Bu yüzden her blok SET QUOTED_IDENTIFIER ON / SET ANSI_NULLS ON ile başlıyor.
    ///    Trigger'lar ise "CREATE TRIGGER batch'in ilk ifadesi olmalıdır" kuralı nedeniyle
    ///    EXEC(...) içinde oluşturuluyor (SET seçenekleri oturum kapsamlıdır, EXEC'e miras kalır).
    ///
    /// 2) EF Core uyumu: EF Core 7+ üretilen anahtarı okumak için "OUTPUT INSERTED" (INTO'suz)
    ///    kullanır, SQL Server ise bunu trigger'lı tablolarda yasaklar (Msg 334). Bu yüzden
    ///    AppDbContext içinde ilgili entity'lere .ToTable(tb => tb.HasTrigger(...)) eklendi;
    ///    o konfigürasyon olmadan bu migration uygulandığı anda uygulamanın tüm kayıt
    ///    işlemleri DbUpdateException ile kırılır.
    /// </summary>
    public partial class AddIsKurallariKisitVeTriggerlar : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ============================================================================
            // 1) İŞ KURALI: Bir hayvanın en fazla BİR adet onaylanmış sahiplenme talebi olabilir.
            //    Filtered unique index kullanılıyor; yalnızca Status = 'Onaylandı' satırları
            //    indekslendiği için aynı hayvana ait sınırsız sayıda Beklemede/Reddedildi
            //    talebi serbest kalır. Uygulama katmanındaki kontrolün aksine bu kural
            //    eşzamanlı (race condition) isteklerde de bozulamaz.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                CREATE UNIQUE INDEX [UQ_AdoptionRequests_TekOnayliTalep]
                    ON [AdoptionRequests] ([AnimalId])
                    WHERE [Status] = N'Onaylandı';
            ");

            // ============================================================================
            // 2) İŞ KURALI: Aynı kişi aynı hayvan için birden fazla BEKLEYEN talep açamaz.
            //    (AnimalId, SahiplenenId) çifti yalnızca Status = 'Beklemede' satırlarında
            //    benzersizdir; talep reddedildikten sonra kişi tekrar başvurabilir.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                CREATE UNIQUE INDEX [UQ_AdoptionRequests_MukerrerBeklemedeTalep]
                    ON [AdoptionRequests] ([AnimalId], [SahiplenenId])
                    WHERE [Status] = N'Beklemede';
            ");

            // ============================================================================
            // 3) İŞ KURALI: Sağlık durumu 'Kritik' olan hayvan için sahiplenme talebi
            //    oluşturulamaz ve mevcut talebi güncellenemez.
            //    Bu kural şu ana kadar yalnızca AnimalService içinde C# tarafında kontrol
            //    ediliyordu; trigger ile veritabanı seviyesine taşınıyor. İhlalde ROLLBACK + THROW.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                EXEC(N'
                CREATE TRIGGER [TR_AdoptionRequests_KritikHayvanEngeli]
                    ON [AdoptionRequests]
                    AFTER INSERT, UPDATE
                AS
                BEGIN
                    SET NOCOUNT ON;

                    IF EXISTS (
                        SELECT 1
                        FROM inserted i
                        INNER JOIN [Animals] a ON a.[Id] = i.[AnimalId]
                        WHERE a.[HealthStatus] = N''Kritik''
                    )
                    BEGIN
                        ROLLBACK TRANSACTION;
                        THROW 50001, N''Sağlık durumu Kritik olan hayvanlar için sahiplenme talebi oluşturulamaz veya güncellenemez.'', 1;
                    END
                END
                ');
            ");

            // ============================================================================
            // 4) İŞ KURALLARI (CHECK constraint):
            //      - Animals.Age            : 0 - 30 yaş aralığı
            //      - Animals.Kilo           : sıfırdan büyük olmalı
            //      - Tedaviler.Maliyet      : negatif olamaz
            //      - AdoptionRequests.Status: yalnızca kodda kullanılan üç değer
            //                                 ('Beklemede', 'Onaylandı', 'Reddedildi')
            //    Bu üç değer AnimalService ve AdoptionRequest modelindeki string sabitlerle birebir aynıdır.
            //    Türkçe karakterlerin korunması için tüm literaller N'...' önekiyle yazıldı;
            //    veritabanı collation'ı Latin1 olduğundan N öneki olmadan 'ı' karakteri bozulurdu.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                ALTER TABLE [Animals]
                    ADD CONSTRAINT [CK_Animals_Age]
                    CHECK ([Age] BETWEEN 0 AND 30);

                ALTER TABLE [Animals]
                    ADD CONSTRAINT [CK_Animals_Kilo]
                    CHECK ([Kilo] > 0);

                ALTER TABLE [Tedaviler]
                    ADD CONSTRAINT [CK_Tedaviler_Maliyet]
                    CHECK ([Maliyet] >= 0);

                ALTER TABLE [AdoptionRequests]
                    ADD CONSTRAINT [CK_AdoptionRequests_Status]
                    CHECK ([Status] IN (N'Beklemede', N'Onaylandı', N'Reddedildi'));
            ");

            // ============================================================================
            // 5) İŞ KURALI: Silinen hayvan kayıtları denetim (audit) tablosuna yazılır.
            //    HayvanLog tablosu bilerek EF modeline dahil EDİLMEDİ; saf SQL nesnesi olduğu
            //    için EF'in model snapshot'ı onu görmez ve sonraki migration'lar ona dokunmaz.
            //    SilenKullanici alanı veritabanı oturumunu (login) tutar; uygulamada kimlik
            //    doğrulama bulunmadığı için uygulama kullanıcısı bilgisi mevcut değildir.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                CREATE TABLE [HayvanLog] (
                    [LogId]          int IDENTITY(1,1) NOT NULL,
                    [HayvanId]       int NOT NULL,
                    [Ad]             nvarchar(60) NOT NULL,
                    [SilinmeTarihi]  datetime2 NOT NULL CONSTRAINT [DF_HayvanLog_SilinmeTarihi] DEFAULT (SYSDATETIME()),
                    [SilenKullanici] nvarchar(128) NULL,
                    CONSTRAINT [PK_HayvanLog] PRIMARY KEY ([LogId])
                );
            ");

            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                EXEC(N'
                CREATE TRIGGER [TR_Animals_SilmeLogu]
                    ON [Animals]
                    AFTER DELETE
                AS
                BEGIN
                    SET NOCOUNT ON;

                    INSERT INTO [HayvanLog] ([HayvanId], [Ad], [SilinmeTarihi], [SilenKullanici])
                    SELECT d.[Id], d.[Name], SYSDATETIME(), SUSER_SNAME()
                    FROM deleted d;
                END
                ');
            ");

            // ============================================================================
            // 6) İŞ KURALI: Bir talep 'Onaylandı' durumuna geçtiğinde, aynı hayvana ait diğer
            //    'Beklemede' talepler otomatik olarak 'Reddedildi' yapılır.
            //    UPDATE([Status]) ve inserted/deleted karşılaştırması sayesinde trigger yalnızca
            //    durum GERÇEKTEN 'Onaylandı'ya geçtiğinde çalışır; zaten onaylı bir satırın
            //    başka bir alanı güncellendiğinde boşuna tetiklenmez.
            //    RECURSIVE_TRIGGERS varsayılan olarak OFF olduğundan trigger kendi UPDATE'i ile
            //    yeniden tetiklenmez.
            // ============================================================================
            migrationBuilder.Sql(@"
                SET QUOTED_IDENTIFIER ON;
                SET ANSI_NULLS ON;

                EXEC(N'
                CREATE TRIGGER [TR_AdoptionRequests_OnaySonrasiDigerleriniReddet]
                    ON [AdoptionRequests]
                    AFTER UPDATE
                AS
                BEGIN
                    SET NOCOUNT ON;

                    IF NOT UPDATE([Status])
                        RETURN;

                    IF NOT EXISTS (
                        SELECT 1
                        FROM inserted i
                        INNER JOIN deleted d ON d.[Id] = i.[Id]
                        WHERE i.[Status] = N''Onaylandı'' AND d.[Status] <> N''Onaylandı''
                    )
                        RETURN;

                    UPDATE ar
                    SET ar.[Status] = N''Reddedildi'',
                        ar.[Notes]  = ISNULL(ar.[Notes], N'''') +
                                      N'' (Bu hayvan için başka bir sahiplenme talebi onaylandığından bu talep otomatik reddedilmiştir.)''
                    FROM [AdoptionRequests] ar
                    INNER JOIN inserted i ON i.[AnimalId] = ar.[AnimalId]
                    INNER JOIN deleted  d ON d.[Id] = i.[Id]
                    WHERE i.[Status] = N''Onaylandı''
                      AND d.[Status] <> N''Onaylandı''
                      AND ar.[Id] <> i.[Id]
                      AND ar.[Status] = N''Beklemede'';
                END
                ');
            ");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Up() ile ters sırada geri alınıyor.

            // 6) Onay sonrası otomatik ret trigger'ı
            migrationBuilder.Sql(@"
                DROP TRIGGER IF EXISTS [TR_AdoptionRequests_OnaySonrasiDigerleriniReddet];
            ");

            // 5) Silme denetimi: önce trigger, sonra log tablosu
            migrationBuilder.Sql(@"
                DROP TRIGGER IF EXISTS [TR_Animals_SilmeLogu];
            ");

            migrationBuilder.Sql(@"
                DROP TABLE IF EXISTS [HayvanLog];
            ");

            // 4) CHECK constraint'ler
            migrationBuilder.Sql(@"
                ALTER TABLE [AdoptionRequests] DROP CONSTRAINT IF EXISTS [CK_AdoptionRequests_Status];
                ALTER TABLE [Tedaviler]        DROP CONSTRAINT IF EXISTS [CK_Tedaviler_Maliyet];
                ALTER TABLE [Animals]          DROP CONSTRAINT IF EXISTS [CK_Animals_Kilo];
                ALTER TABLE [Animals]          DROP CONSTRAINT IF EXISTS [CK_Animals_Age];
            ");

            // 3) Kritik sağlık durumu engeli trigger'ı
            migrationBuilder.Sql(@"
                DROP TRIGGER IF EXISTS [TR_AdoptionRequests_KritikHayvanEngeli];
            ");

            // 2) ve 1) Filtered unique index'ler
            migrationBuilder.Sql(@"
                DROP INDEX IF EXISTS [UQ_AdoptionRequests_MukerrerBeklemedeTalep] ON [AdoptionRequests];
                DROP INDEX IF EXISTS [UQ_AdoptionRequests_TekOnayliTalep] ON [AdoptionRequests];
            ");
        }
    }
}
