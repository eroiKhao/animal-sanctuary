using System.Globalization;
using System.Diagnostics;
using AnimalSanctuary.Models;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace AnimalSanctuary.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchString, int? speciesFilter,
            string genderFilter, string healthFilter, string sortOrder)
        {
            ViewBag.TotalAnimals = _context.Animals.Count();
            ViewBag.AvailableAnimals = _context.Animals.Count(a => a.Status == "Available");
            ViewBag.AdoptedAnimals = _context.Animals.Count(a => a.Status == "Adopted");
            ViewBag.SpeciesCount = _context.Species.Count();

            ViewData["SearchString"] = searchString;
            ViewData["SpeciesFilter"] = speciesFilter;
            ViewData["GenderFilter"] = genderFilter;
            ViewData["HealthFilter"] = healthFilter;
            ViewData["SortOrder"] = sortOrder;

            var animals = _context.Animals.Include(a => a.Species).AsQueryable();

            if (!string.IsNullOrEmpty(searchString))
            {
                animals = animals.Where(a => a.NameUk.Contains(searchString)
                                          || a.NameEn.Contains(searchString)
                                          || a.DescriptionUk.Contains(searchString)
                                          || a.DescriptionEn.Contains(searchString));
            }

            if (speciesFilter.HasValue && speciesFilter.Value > 0)
            {
                animals = animals.Where(a => a.SpeciesId == speciesFilter.Value);
            }

            if (!string.IsNullOrEmpty(genderFilter))
            {
                animals = animals.Where(a => a.Gender == genderFilter);
            }

            if (!string.IsNullOrEmpty(healthFilter))
            {
                animals = animals.Where(a => a.HealthStatus == healthFilter);
            }

            switch (sortOrder)
            {
                case "name":
                    // Сортуємо за назвою тієї мови, яка зараз активна
                    animals = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "uk"
                        ? animals.OrderBy(a => a.NameUk)
                        : animals.OrderBy(a => a.NameEn);
                    break;
                case "age":
                    animals = animals.OrderBy(a => a.AgeMonths);
                    break;
                default:
                    animals = animals.OrderByDescending(a => a.CreatedAt);
                    break;
            }

            var species = _context.Species
                .AsNoTracking()
                .ToList()
                .OrderBy(s => s.LocalizedName)
                .ToList();

            ViewBag.SpeciesList = new SelectList(species, "Id", "LocalizedName", speciesFilter);

            return View(animals.ToList());
        }

        [HttpPost]
        public IActionResult SetLanguage(string culture, string? returnUrl)
        {
            if (culture != "uk" && culture != "en")
            {
                culture = "uk";
            }

            Response.Cookies.Append(
                CookieRequestCultureProvider.DefaultCookieName,
                CookieRequestCultureProvider.MakeCookieValue(new RequestCulture(culture)),
                new CookieOptions
                {
                    Expires = DateTimeOffset.UtcNow.AddYears(1),
                    IsEssential = true,
                    Path = "/"
                });

            if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
            {
                return LocalRedirect(returnUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        public IActionResult About()
        {
            return View();
        }

        public IActionResult SupportUs()
        {
            return View();
        }

        public IActionResult Contact()
        {
            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}
