using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using BarinakYonetimSistemi.Models;
using BarinakYonetimSistemi.Services;
using Microsoft.AspNetCore.Mvc;

namespace BarinakYonetimSistemi.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IAnimalService _animalService;

        public HomeController(ILogger<HomeController> logger, IAnimalService animalService)
        {
            _logger = logger;
            _animalService = animalService;
        }

        public async Task<IActionResult> Index()
        {
            var animals = await _animalService.GetAllAnimalsAsync();
            var requests = await _animalService.GetAdoptionRequestsAsync();

            int total = animals.Count();
            int adopted = animals.Count(a => string.Equals(a.AdoptionStatus, "Sahiplendirildi", System.StringComparison.OrdinalIgnoreCase));

            ViewBag.TotalAnimals = total;
            ViewBag.AdoptedAnimals = adopted;
            ViewBag.AvailableAnimals = animals.Count(a => string.Equals(a.AdoptionStatus, "Sahiplendirilebilir", System.StringComparison.OrdinalIgnoreCase));
            ViewBag.CriticalAnimals = animals.Count(a => string.Equals(a.HealthStatus, "Kritik", System.StringComparison.OrdinalIgnoreCase));
            ViewBag.PendingRequests = requests.Count(r => string.Equals(r.Status, "Beklemede", System.StringComparison.OrdinalIgnoreCase));
            ViewBag.AdoptionRate = total > 0 ? (int)System.Math.Round((double)adopted / total * 100) : 0;

            // Also send latest added 3 animals for a nice homepage slider/list
            ViewBag.LatestAnimals = animals.Take(3).ToList();

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
