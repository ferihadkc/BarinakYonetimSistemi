using BarinakYonetimSistemi.Models;
using BarinakYonetimSistemi.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace BarinakYonetimSistemi.Services
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository _repository;

        public AnimalService(IAnimalRepository repository)
        {
            _repository = repository;
        }

        // --- Animal CRUD ---

        public async Task<IEnumerable<Animal>> GetAllAnimalsAsync()
        {
            return await _repository.GetAllAnimalsAsync();
        }

        public async Task<Animal?> GetAnimalByIdAsync(int id)
        {
            return await _repository.GetAnimalByIdAsync(id);
        }

        public async Task AddAnimalAsync(Animal animal)
        {
            if (string.IsNullOrWhiteSpace(animal.Name))
                throw new ArgumentException("Hayvan adı boş bırakılamaz.");

            await _repository.AddAnimalAsync(animal);
            await _repository.SaveChangesAsync();
        }

        public async Task UpdateAnimalAsync(Animal animal)
        {
            var existing = await _repository.GetAnimalByIdAsync(animal.Id);
            if (existing == null)
                throw new KeyNotFoundException("Güncellenecek hayvan bulunamadı.");

            existing.Name = animal.Name;
            existing.IrkId = animal.IrkId;
            existing.Age = animal.Age;
            existing.Cinsiyet = animal.Cinsiyet;
            existing.Kilo = animal.Kilo;
            existing.MikrocipNo = animal.MikrocipNo;
            existing.KisirlastirildiMi = animal.KisirlastirildiMi;
            existing.BarinagaGirisTarihi = animal.BarinagaGirisTarihi;
            existing.SahiplendirilmeTarihi = animal.SahiplendirilmeTarihi;
            existing.HealthStatus = animal.HealthStatus;
            existing.AdoptionStatus = animal.AdoptionStatus;
            existing.Description = animal.Description;
            existing.ImageUrl = animal.ImageUrl;

            await _repository.UpdateAnimalAsync(existing);
            await _repository.SaveChangesAsync();
        }

        public async Task DeleteAnimalAsync(int id)
        {
            await _repository.DeleteAnimalAsync(id);
            await _repository.SaveChangesAsync();
        }

        // --- Lookup data ---

        public async Task<IEnumerable<Irk>> GetAllIrklarAsync()
        {
            return await _repository.GetAllIrklarAsync();
        }

        public async Task<IEnumerable<Tur>> GetAllTurlerAsync()
        {
            return await _repository.GetAllTurlerAsync();
        }

        // --- Adoption Request management ---

        public async Task<IEnumerable<AdoptionRequest>> GetAdoptionRequestsAsync()
        {
            return await _repository.GetAdoptionRequestsAsync();
        }

        public async Task<AdoptionRequest?> GetAdoptionRequestByIdAsync(int id)
        {
            return await _repository.GetAdoptionRequestByIdAsync(id);
        }

        public async Task<bool> SubmitAdoptionRequestAsync(AdoptionRequest request, Sahiplenen sahiplenen)
        {
            var animal = await _repository.GetAnimalByIdAsync(request.AnimalId);
            if (animal == null)
            {
                throw new KeyNotFoundException("Sahiplenilmek istenen hayvan bulunamadı.");
            }

            // CRITICAL BUSINESS RULE: "Sağlık durumu kritik olan sahiplendirilemez"
            if (string.Equals(animal.HealthStatus, "Kritik", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Sağlık durumu 'Kritik' olan hayvanlar sahiplendirilemez. Öncelikle tedavisi tamamlanmalıdır.");
            }

            if (string.Equals(animal.AdoptionStatus, "Sahiplendirildi", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Bu hayvan zaten sahiplendirilmiştir.");
            }

            // Basvuran kisi T.C. Kimlik numarasindan bulunur; sistemde yoksa yeni bir Sahiplenen kaydi acilir.
            // Boylece ayni kisi birden fazla basvuru yaptiginda tekrarli kisi kaydi olusmaz.
            var mevcutSahiplenen = await _repository.GetSahiplenenByTcKimlikAsync(sahiplenen.TCKimlik);
            if (mevcutSahiplenen != null)
            {
                mevcutSahiplenen.AdSoyad = sahiplenen.AdSoyad;
                mevcutSahiplenen.Email = sahiplenen.Email;
                mevcutSahiplenen.Telefon = sahiplenen.Telefon;
                mevcutSahiplenen.Adres = sahiplenen.Adres;
                mevcutSahiplenen.EvTipi = sahiplenen.EvTipi;
                mevcutSahiplenen.BahceVarMi = sahiplenen.BahceVarMi;
                mevcutSahiplenen.OncekiDeneyim = sahiplenen.OncekiDeneyim;

                request.SahiplenenId = mevcutSahiplenen.KisiId;
            }
            else
            {
                await _repository.AddSahiplenenAsync(sahiplenen);

                // Yeni kisi henuz veritabanina yazilmadigi icin FK degerini EF navigation uzerinden bagliyoruz;
                // SaveChanges sirasinda uretilen KisiId otomatik olarak SahiplenenId alanina yansitilir.
                request.Sahiplenen = sahiplenen;
            }

            request.RequestDate = DateTime.Now;
            request.Status = "Beklemede";

            await _repository.AddAdoptionRequestAsync(request);

            // Update animal adoption status to show it is under evaluation
            if (animal.AdoptionStatus == "Sahiplendirilebilir")
            {
                animal.AdoptionStatus = "Beklemede";
                await _repository.UpdateAnimalAsync(animal);
            }

            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ApproveAdoptionRequestAsync(int requestId)
        {
            var request = await _repository.GetAdoptionRequestByIdAsync(requestId);
            if (request == null)
            {
                throw new KeyNotFoundException("Sahiplenme talebi bulunamadı.");
            }

            if (request.Status != "Beklemede")
            {
                throw new InvalidOperationException("Yalnızca 'Beklemede' olan talepler onaylanabilir.");
            }

            var animal = request.Animal;
            if (animal == null)
            {
                throw new InvalidOperationException("Sahiplenme talebine ait hayvan bilgisine ulaşılamadı.");
            }

            // CRITICAL BUSINESS RULE CHECK ON APPROVAL
            if (string.Equals(animal.HealthStatus, "Kritik", StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("Hayvanın sağlık durumu 'Kritik' olduğu için sahiplenme talebi onaylanamaz!");
            }

            // Approve this request
            request.Status = "Onaylandı";
            await _repository.UpdateAdoptionRequestAsync(request);

            // Update animal status to adopted
            animal.AdoptionStatus = "Sahiplendirildi";
            animal.SahiplendirilmeTarihi = DateTime.Now;
            await _repository.UpdateAnimalAsync(animal);

            // Reject all other pending requests for the same animal
            var allRequests = await _repository.GetAdoptionRequestsAsync();
            var otherPendingRequests = allRequests.Where(r => r.AnimalId == animal.Id && r.Id != requestId && r.Status == "Beklemede");
            foreach (var otherReq in otherPendingRequests)
            {
                otherReq.Status = "Reddedildi";
                otherReq.Notes += " (Bu hayvan başka bir sahiplenme talebi onaylandığı için bu talep otomatik reddedilmiştir.)";
                await _repository.UpdateAdoptionRequestAsync(otherReq);
            }

            await _repository.SaveChangesAsync();
            return true;
        }

        public async Task<bool> RejectAdoptionRequestAsync(int requestId)
        {
            var request = await _repository.GetAdoptionRequestByIdAsync(requestId);
            if (request == null)
            {
                throw new KeyNotFoundException("Sahiplenme talebi bulunamadı.");
            }

            if (request.Status != "Beklemede")
            {
                throw new InvalidOperationException("Yalnızca 'Beklemede' olan talepler reddedilebilir.");
            }

            request.Status = "Reddedildi";
            await _repository.UpdateAdoptionRequestAsync(request);

            // Check if there are other pending requests for the same animal
            var animal = request.Animal;
            if (animal != null)
            {
                var allRequests = await _repository.GetAdoptionRequestsAsync();
                var remainingRequests = allRequests.Any(r => r.AnimalId == animal.Id && r.Id != requestId && r.Status == "Beklemede");
                
                // If no other pending requests exist, revert the animal status to "Sahiplendirilebilir"
                if (!remainingRequests && animal.AdoptionStatus == "Beklemede")
                {
                    animal.AdoptionStatus = "Sahiplendirilebilir";
                    animal.SahiplendirilmeTarihi = null;
                    await _repository.UpdateAnimalAsync(animal);
                }
            }

            await _repository.SaveChangesAsync();
            return true;
        }
    }
}
