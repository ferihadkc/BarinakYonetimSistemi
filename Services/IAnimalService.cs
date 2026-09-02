using BarinakYonetimSistemi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarinakYonetimSistemi.Services
{
    public interface IAnimalService
    {
        // Animal CRUD
        Task<IEnumerable<Animal>> GetAllAnimalsAsync();
        Task<Animal?> GetAnimalByIdAsync(int id);
        Task AddAnimalAsync(Animal animal);
        Task UpdateAnimalAsync(Animal animal);
        Task DeleteAnimalAsync(int id);

        // Lookup data for dropdowns
        Task<IEnumerable<Irk>> GetAllIrklarAsync();
        Task<IEnumerable<Tur>> GetAllTurlerAsync();

        // Adoption Request management
        Task<IEnumerable<AdoptionRequest>> GetAdoptionRequestsAsync();
        Task<AdoptionRequest?> GetAdoptionRequestByIdAsync(int id);
        Task<bool> SubmitAdoptionRequestAsync(AdoptionRequest request, Sahiplenen sahiplenen);
        Task<bool> ApproveAdoptionRequestAsync(int requestId);
        Task<bool> RejectAdoptionRequestAsync(int requestId);
    }
}
