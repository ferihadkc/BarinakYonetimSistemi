using BarinakYonetimSistemi.Models;
using BarinakYonetimSistemi.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Threading.Tasks;

namespace BarinakYonetimSistemi.Controllers
{
    public class AnimalController : Controller
    {
        private readonly IAnimalService _animalService;

        public AnimalController(IAnimalService animalService)
        {
            _animalService = animalService;
        }

        // GET: Animal
        public async Task<IActionResult> Index(string searchString, string species, string healthStatus)
        {
            var animals = await _animalService.GetAllAnimalsAsync();

            // Store values in ViewBag to keep them in form inputs on reload
            ViewBag.SearchString = searchString;
            ViewBag.SelectedSpecies = species;
            ViewBag.SelectedHealthStatus = healthStatus;

            // Generate list of distinct species for dropdown (species now comes from the Tur lookup table)
            ViewBag.SpeciesList = animals.Select(a => a.Irk?.Tur?.TurAdi)
                                         .Where(t => !string.IsNullOrWhiteSpace(t))
                                         .Distinct()
                                         .OrderBy(t => t)
                                         .ToList();

            // Apply search filter (Name or Breed name)
            if (!string.IsNullOrWhiteSpace(searchString))
            {
                animals = animals.Where(a => a.Name.Contains(searchString, System.StringComparison.OrdinalIgnoreCase) || 
                                             (a.Irk != null && a.Irk.IrkAdi.Contains(searchString, System.StringComparison.OrdinalIgnoreCase))).ToList();
            }

            // Apply species filter
            if (!string.IsNullOrWhiteSpace(species))
            {
                animals = animals.Where(a => string.Equals(a.Irk?.Tur?.TurAdi, species, System.StringComparison.OrdinalIgnoreCase)).ToList();
            }

            // Apply health status filter
            if (!string.IsNullOrWhiteSpace(healthStatus))
            {
                animals = animals.Where(a => string.Equals(a.HealthStatus, healthStatus, System.StringComparison.OrdinalIgnoreCase)).ToList();
            }

            return View(animals);
        }

        // GET: Animal/Details/5
        public async Task<IActionResult> Details(int id)
        {
            var animal = await _animalService.GetAnimalByIdAsync(id);
            if (animal == null)
            {
                return NotFound();
            }
            return View(animal);
        }

        // GET: Animal/Create
        public async Task<IActionResult> Create()
        {
            await PopulateIrkListAsync();
            return View();
        }

        // POST: Animal/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal animal)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _animalService.AddAnimalAsync(animal);
                    TempData["SuccessMessage"] = $"{animal.Name} başarıyla sisteme eklendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Hata oluştu: {ex.Message}");
                }
            }

            await PopulateIrkListAsync(animal.IrkId);
            return View(animal);
        }

        // GET: Animal/Edit/5
        public async Task<IActionResult> Edit(int id)
        {
            var animal = await _animalService.GetAnimalByIdAsync(id);
            if (animal == null)
            {
                return NotFound();
            }

            await PopulateIrkListAsync(animal.IrkId);
            return View(animal);
        }

        // POST: Animal/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal animal)
        {
            if (id != animal.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    await _animalService.UpdateAnimalAsync(animal);
                    TempData["SuccessMessage"] = $"{animal.Name} bilgileri başarıyla güncellendi.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Güncelleme sırasında hata oluştu: {ex.Message}");
                }
            }

            await PopulateIrkListAsync(animal.IrkId);
            return View(animal);
        }

        // GET: Animal/Delete/5
        public async Task<IActionResult> Delete(int id)
        {
            var animal = await _animalService.GetAnimalByIdAsync(id);
            if (animal == null)
            {
                return NotFound();
            }
            return View(animal);
        }

        // POST: Animal/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            try
            {
                var animal = await _animalService.GetAnimalByIdAsync(id);
                string animalName = animal != null ? animal.Name : "Hayvan";
                
                await _animalService.DeleteAnimalAsync(id);
                TempData["SuccessMessage"] = $"{animalName} barınak kaydı başarıyla silindi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Silme işlemi başarısız: {ex.Message}";
            }
            return RedirectToAction(nameof(Index));
        }

        // GET: Animal/RequestAdoption/5
        public async Task<IActionResult> RequestAdoption(int id)
        {
            var animal = await _animalService.GetAnimalByIdAsync(id);
            if (animal == null)
            {
                return NotFound();
            }

            if (string.Equals(animal.HealthStatus, "Kritik", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = $"Üzgünüz, {animal.Name} isimli hayvanın sağlık durumu 'Kritik' olduğu için şu an sahiplenme başvurusu yapılamaz.";
                return RedirectToAction(nameof(Details), new { id = animal.Id });
            }

            if (string.Equals(animal.AdoptionStatus, "Sahiplendirildi", StringComparison.OrdinalIgnoreCase))
            {
                TempData["ErrorMessage"] = $"Bu hayvan zaten sahiplendirilmiştir.";
                return RedirectToAction(nameof(Details), new { id = animal.Id });
            }

            var model = new AdoptionRequestFormViewModel
            {
                AnimalId = animal.Id,
                Animal = animal
            };

            return View(model);
        }

      // POST: Animal/RequestAdoption
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequestAdoption(AdoptionRequestFormViewModel model)
        {
            // Re-fetch animal so validation can be completed and view gets populated if error occurs
            var animal = await _animalService.GetAnimalByIdAsync(model.AnimalId);
            model.Animal = animal;

            // Remove Animal navigation from ModelState check since it's populated on save
            ModelState.Remove("Animal");

            if (ModelState.IsValid)
            {
                try
                {
                    var sahiplenen = new Sahiplenen
                    {
                        TCKimlik = model.TCKimlik,
                        AdSoyad = model.AdSoyad,
                        Email = model.Email,
                        Telefon = model.Telefon,
                        Adres = model.Adres,
                        EvTipi = model.EvTipi,
                        BahceVarMi = model.BahceVarMi,
                        OncekiDeneyim = model.OncekiDeneyim
                    };

                    var request = new AdoptionRequest
                    {
                        AnimalId = model.AnimalId,
                        Notes = model.Notes
                    };

                    await _animalService.SubmitAdoptionRequestAsync(request, sahiplenen);
                    TempData["SuccessMessage"] = "Sahiplenme talebiniz başarıyla kaydedilmiştir. İnceleme sonrası sizinle iletişime geçilecektir.";
                    return RedirectToAction(nameof(Index));
                }
                catch (InvalidOperationException ex)
                {
                    ModelState.AddModelError("", ex.Message);
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", $"Bir hata oluştu: {ex.Message}");
                }
            }
            
            return View(model);
        }
        // GET: Animal/AdoptionRequests
        public async Task<IActionResult> AdoptionRequests()
        {
            var requests = await _animalService.GetAdoptionRequestsAsync();
            return View(requests);
        }

        // POST: Animal/ApproveRequest/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ApproveRequest(int id)
        {
            try
            {
                await _animalService.ApproveAdoptionRequestAsync(id);
                TempData["SuccessMessage"] = "Sahiplenme talebi onaylandı! Hayvan sahiplendirildi olarak işaretlendi ve diğer bekleyen talepler otomatik olarak reddedildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Onaylama hatası: {ex.Message}";
            }
            return RedirectToAction(nameof(AdoptionRequests));
        }

        // POST: Animal/RejectRequest/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RejectRequest(int id)
        {
            try
            {
                await _animalService.RejectAdoptionRequestAsync(id);
                TempData["SuccessMessage"] = "Sahiplenme talebi reddedildi.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Reddetme hatası: {ex.Message}";
            }
            return RedirectToAction(nameof(AdoptionRequests));
        }

        // Fills the breed dropdown, showing each breed together with the species it belongs to.
        private async Task PopulateIrkListAsync(int? selectedIrkId = null)
        {
            var irklar = await _animalService.GetAllIrklarAsync();

            ViewBag.IrkList = new SelectList(
                irklar.Select(i => new { i.IrkId, GosterimAdi = $"{i.Tur?.TurAdi} — {i.IrkAdi}" }),
                "IrkId",
                "GosterimAdi",
                selectedIrkId);
        }
    }
}
