using BarinakYonetimSistemi.Data;
using BarinakYonetimSistemi.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace BarinakYonetimSistemi.Repositories
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly AppDbContext _context;

        public AnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        // --- Animal Operations ---

        public async Task<IEnumerable<Animal>> GetAllAnimalsAsync()
        {
            return await _context.Animals
                .Include(a => a.AdoptionRequests)
                .Include(a => a.Irk)
                    .ThenInclude(i => i!.Tur)
                .ToListAsync();
        }

        public async Task<Animal?> GetAnimalByIdAsync(int id)
        {
            return await _context.Animals
                .Include(a => a.AdoptionRequests)
                .Include(a => a.Irk)
                    .ThenInclude(i => i!.Tur)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task AddAnimalAsync(Animal animal)
        {
            await _context.Animals.AddAsync(animal);
        }

        public async Task UpdateAnimalAsync(Animal animal)
        {
            _context.Animals.Update(animal);
            await Task.CompletedTask; // Keep it async signature friendly
        }

        public async Task DeleteAnimalAsync(int id)
        {
            var animal = await _context.Animals.FindAsync(id);
            if (animal != null)
            {
                _context.Animals.Remove(animal);
            }
        }

        // --- Adoption Request Operations ---

        public async Task<IEnumerable<AdoptionRequest>> GetAdoptionRequestsAsync()
        {
            return await _context.AdoptionRequests
                .Include(ar => ar.Sahiplenen)
                .Include(ar => ar.Animal)
                    .ThenInclude(a => a!.Irk)
                        .ThenInclude(i => i!.Tur)
                .OrderByDescending(ar => ar.RequestDate)
                .ToListAsync();
        }

        public async Task<AdoptionRequest?> GetAdoptionRequestByIdAsync(int id)
        {
            return await _context.AdoptionRequests
                .Include(ar => ar.Sahiplenen)
                .Include(ar => ar.Animal)
                    .ThenInclude(a => a!.Irk)
                        .ThenInclude(i => i!.Tur)
                .FirstOrDefaultAsync(ar => ar.Id == id);
        }

        public async Task AddAdoptionRequestAsync(AdoptionRequest request)
        {
            await _context.AdoptionRequests.AddAsync(request);
        }

        public async Task UpdateAdoptionRequestAsync(AdoptionRequest request)
        {
            _context.AdoptionRequests.Update(request);
            await Task.CompletedTask;
        }

        // --- Lookup Operations (Tur / Irk) ---

        public async Task<IEnumerable<Irk>> GetAllIrklarAsync()
        {
            return await _context.Irklar
                .Include(i => i.Tur)
                .OrderBy(i => i.Tur!.TurAdi)
                .ThenBy(i => i.IrkAdi)
                .ToListAsync();
        }

        public async Task<IEnumerable<Tur>> GetAllTurlerAsync()
        {
            return await _context.Turler
                .OrderBy(t => t.TurAdi)
                .ToListAsync();
        }

        // --- Person Operations (Kisi hiyerarsisi) ---

        public async Task<Sahiplenen?> GetSahiplenenByTcKimlikAsync(string tcKimlik)
        {
            return await _context.Sahiplenenler
                .FirstOrDefaultAsync(s => s.TCKimlik == tcKimlik);
        }

        public async Task AddSahiplenenAsync(Sahiplenen sahiplenen)
        {
            await _context.Sahiplenenler.AddAsync(sahiplenen);
        }

        // --- Save Changes ---

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
