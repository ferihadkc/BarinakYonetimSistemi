using BarinakYonetimSistemi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarinakYonetimSistemi.Repositories
{
    public interface IAnimalRepository
    {
        // Animal operations
        Task<IEnumerable<Animal>> GetAllAnimalsAsync();
        Task<Animal?> GetAnimalByIdAsync(int id);
        Task AddAnimalAsync(Animal animal);
        Task UpdateAnimalAsync(Animal animal);
        Task DeleteAnimalAsync(int id);

        // Adoption request operations
        Task<IEnumerable<AdoptionRequest>> GetAdoptionRequestsAsync();
        Task<AdoptionRequest?> GetAdoptionRequestByIdAsync(int id);
        Task AddAdoptionRequestAsync(AdoptionRequest request);
        Task UpdateAdoptionRequestAsync(AdoptionRequest request);

        // Person operations
        Task<Sahiplenen?> GetSahiplenenByTcKimlikAsync(string tcKimlik);
        Task AddSahiplenenAsync(Sahiplenen sahiplenen);

        // Lookup operations
        Task<IEnumerable<Irk>> GetAllIrklarAsync();
        Task<IEnumerable<Tur>> GetAllTurlerAsync();

        // Unit of work persistence
        Task SaveChangesAsync();
    }
}
