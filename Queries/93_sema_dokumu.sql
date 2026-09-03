/* =====================================================================
   93 - SEMA DOKUMU
   ---------------------------------------------------------------------
   Veritabanindaki tum tablolarin sutunlarini, PK/FK/UNIQUE/CHECK
   kisitlarini, tetikleyicileri ve satir sayilarini sistem katalog
   goruntulerinden (sys.*) cikarir.

   VERITABANI_SEMASI.md dosyasi bu betigin ciktisindan uretilmistir;
   sema degistiginde betigi tekrar calistirip dokumani guncelleyin.

   Calistirma:
     sqlcmd -S "(localdb)\mssqllocaldb" -d BarinakYonetimDb -I -f 65001 ^
            -W -s"|" -i 93_sema_dokumu.sql
   ===================================================================== */

SET NOCOUNT ON;

-- 1) SUTUNLAR
SELECT
    t.name AS Tablo,
    c.column_id AS Sira,
    c.name AS Sutun,
    ty.name +
      CASE WHEN ty.name IN ('nvarchar','nchar','varchar','char','varbinary','binary')
           THEN '(' + CASE WHEN c.max_length = -1 THEN 'MAX'
                           WHEN ty.name IN ('nvarchar','nchar') THEN CAST(c.max_length/2 AS varchar(10))
                           ELSE CAST(c.max_length AS varchar(10)) END + ')'
           WHEN ty.name IN ('decimal','numeric')
           THEN '(' + CAST(c.precision AS varchar(10)) + ',' + CAST(c.scale AS varchar(10)) + ')'
           WHEN ty.name IN ('datetime2','time','datetimeoffset')
           THEN '(' + CAST(c.scale AS varchar(10)) + ')'
           ELSE '' END AS VeriTipi,
    CASE WHEN c.is_nullable = 1 THEN 'NULL' ELSE 'NOT NULL' END AS Nullable,
    CASE WHEN c.is_identity = 1 THEN 'IDENTITY' ELSE '' END AS Identity_,
    ISNULL(dc.definition, '') AS Varsayilan
FROM sys.tables t
    JOIN sys.columns c ON c.object_id = t.object_id
    JOIN sys.types ty ON ty.user_type_id = c.user_type_id
    LEFT JOIN sys.default_constraints dc ON dc.object_id = c.default_object_id
ORDER BY t.name, c.column_id;
GO

-- 2) PRIMARY KEY
SELECT
    t.name AS Tablo,
    kc.name AS KisitAdi,
    STUFF((SELECT ', ' + c2.name
           FROM sys.index_columns ic2
               JOIN sys.columns c2 ON c2.object_id = ic2.object_id AND c2.column_id = ic2.column_id
           WHERE ic2.object_id = i.object_id AND ic2.index_id = i.index_id
           ORDER BY ic2.key_ordinal
           FOR XML PATH('')), 1, 2, '') AS Sutunlar
FROM sys.key_constraints kc
    JOIN sys.tables t ON t.object_id = kc.parent_object_id
    JOIN sys.indexes i ON i.object_id = kc.parent_object_id AND i.index_id = kc.unique_index_id
WHERE kc.type = 'PK'
ORDER BY t.name;
GO

-- 3) FOREIGN KEY
SELECT
    tp.name AS Tablo,
    fk.name AS KisitAdi,
    STUFF((SELECT ', ' + cp.name FROM sys.foreign_key_columns fkc2
           JOIN sys.columns cp ON cp.object_id = fkc2.parent_object_id AND cp.column_id = fkc2.parent_column_id
           WHERE fkc2.constraint_object_id = fk.object_id ORDER BY fkc2.constraint_column_id
           FOR XML PATH('')), 1, 2, '') AS Sutunlar,
    tr.name AS ReferansTablo,
    STUFF((SELECT ', ' + cr.name FROM sys.foreign_key_columns fkc3
           JOIN sys.columns cr ON cr.object_id = fkc3.referenced_object_id AND cr.column_id = fkc3.referenced_column_id
           WHERE fkc3.constraint_object_id = fk.object_id ORDER BY fkc3.constraint_column_id
           FOR XML PATH('')), 1, 2, '') AS ReferansSutun,
    fk.delete_referential_action_desc AS OnDelete,
    fk.update_referential_action_desc AS OnUpdate
FROM sys.foreign_keys fk
    JOIN sys.tables tp ON tp.object_id = fk.parent_object_id
    JOIN sys.tables tr ON tr.object_id = fk.referenced_object_id
ORDER BY tp.name, fk.name;
GO

-- 4) UNIQUE (kisit + indeks, filtreli olanlar dahil)
SELECT
    t.name AS Tablo,
    i.name AS Ad,
    CASE WHEN kc.name IS NOT NULL THEN 'UNIQUE CONSTRAINT' ELSE 'UNIQUE INDEX' END AS Tur,
    STUFF((SELECT ', ' + c2.name
           FROM sys.index_columns ic2
               JOIN sys.columns c2 ON c2.object_id = ic2.object_id AND c2.column_id = ic2.column_id
           WHERE ic2.object_id = i.object_id AND ic2.index_id = i.index_id AND ic2.is_included_column = 0
           ORDER BY ic2.key_ordinal FOR XML PATH('')), 1, 2, '') AS Sutunlar,
    ISNULL(i.filter_definition, '') AS Filtre
FROM sys.indexes i
    JOIN sys.tables t ON t.object_id = i.object_id
    LEFT JOIN sys.key_constraints kc ON kc.parent_object_id = i.object_id AND kc.unique_index_id = i.index_id AND kc.type = 'UQ'
WHERE i.is_unique = 1 AND i.is_primary_key = 0
ORDER BY t.name, i.name;
GO

-- 5) CHECK
SELECT t.name AS Tablo, cc.name AS KisitAdi, cc.definition AS Tanim
FROM sys.check_constraints cc
    JOIN sys.tables t ON t.object_id = cc.parent_object_id
ORDER BY t.name, cc.name;
GO

-- 6) TRIGGER
SELECT t.name AS Tablo, tr.name AS Trigger_,
       CASE WHEN tr.is_disabled = 1 THEN 'PASIF' ELSE 'AKTIF' END AS Durum
FROM sys.triggers tr JOIN sys.tables t ON t.object_id = tr.parent_id
ORDER BY t.name, tr.name;
GO

-- 7) SATIR SAYILARI
SELECT t.name AS Tablo, SUM(p.rows) AS SatirSayisi
FROM sys.tables t JOIN sys.partitions p ON p.object_id = t.object_id AND p.index_id IN (0,1)
GROUP BY t.name ORDER BY t.name;
GO
