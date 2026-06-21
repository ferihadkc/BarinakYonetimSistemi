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
                .ToListAsync();
        }

        public async Task<Animal?> GetAnimalByIdAsync(int id)
        {
            return await _context.Animals
                .Include(a => a.AdoptionRequests)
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
                .Include(ar => ar.Animal)
                .OrderByDescending(ar => ar.RequestDate)
                .ToListAsync();
        }

        public async Task<AdoptionRequest?> GetAdoptionRequestByIdAsync(int id)
        {
            return await _context.AdoptionRequests
                .Include(ar => ar.Animal)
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

        // --- Save Changes ---

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
