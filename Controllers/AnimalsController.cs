using System.Globalization;
using AnimalSanctuary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AnimalSanctuary.Controllers
{
    [Authorize(Roles = "Manager,Administrator")]
    public class AnimalsController : Controller
    {
        private static readonly string[] AllowedPhotoExtensions = { ".jpg", ".jpeg", ".png" };
        private const long MaxPhotoBytes = 2 * 1024 * 1024;
        private const string UploadsFolder = "uploads";

        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AnimalsController(ApplicationDbContext context,
            IWebHostEnvironment environment,
            IStringLocalizer<SharedResource> localizer)
        {
            _context = context;
            _environment = environment;
            _localizer = localizer;
        }

        public IActionResult Index(string searchString, int? speciesFilter,
            string genderFilter, string healthFilter, string sortOrder)
        {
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

            ViewBag.SpeciesList = BuildSpeciesList(speciesFilter);

            return View(animals.ToList());
        }

        [AllowAnonymous]
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animal = _context.Animals
                .Include(a => a.Species)
                .FirstOrDefault(a => a.Id == id);

            if (animal == null)
            {
                return NotFound();
            }

            return View(animal);
        }

        public IActionResult Create()
        {
            PopulateDropDownLists();
            return View(new Animal { Status = "Available", HealthStatus = "Healthy" });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Animal animal, IFormFile? photoFile)
        {
            NormalizeSpeciesError();
            ValidatePhotoFile(photoFile);

            if (ModelState.IsValid)
            {
                if (photoFile != null && photoFile.Length > 0)
                {
                    animal.PhotoUrl = await SavePhotoAsync(photoFile);
                }

                animal.CreatedAt = DateTime.Now;
                _context.Animals.Add(animal);
                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists();
            return View(animal);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animal = _context.Animals.Find(id);
            if (animal == null)
            {
                return NotFound();
            }

            PopulateDropDownLists();
            return View(animal);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Animal animal, IFormFile? photoFile)
        {
            if (id != animal.Id)
            {
                return NotFound();
            }

            NormalizeSpeciesError();
            ValidatePhotoFile(photoFile);

            if (ModelState.IsValid)
            {
                if (photoFile != null && photoFile.Length > 0)
                {
                    var previousPhoto = _context.Animals
                        .AsNoTracking()
                        .Where(a => a.Id == animal.Id)
                        .Select(a => a.PhotoUrl)
                        .FirstOrDefault();

                    animal.PhotoUrl = await SavePhotoAsync(photoFile);
                    DeleteUploadedPhoto(previousPhoto);
                }

                try
                {
                    _context.Animals.Update(animal);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Animals.Any(a => a.Id == animal.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            PopulateDropDownLists();
            return View(animal);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var animal = _context.Animals
                .Include(a => a.Species)
                .FirstOrDefault(a => a.Id == id);

            if (animal == null)
            {
                return NotFound();
            }

            return View(animal);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var animal = _context.Animals.Find(id);
            if (animal != null)
            {
                var photoUrl = animal.PhotoUrl;
                _context.Animals.Remove(animal);
                _context.SaveChanges();
                DeleteUploadedPhoto(photoUrl);
            }

            return RedirectToAction(nameof(Index));
        }

        private void NormalizeSpeciesError()
        {
            var entry = ModelState["SpeciesId"];

            if (entry == null || entry.ValidationState != ModelValidationState.Invalid)
            {
                return;
            }

            entry.Errors.Clear();
            ModelState.AddModelError("SpeciesId", _localizer["Val_Animal_Species_Required"].Value);
        }

        private void ValidatePhotoFile(IFormFile? photoFile)
        {
            if (photoFile == null || photoFile.Length == 0)
            {
                return;
            }

            var extension = Path.GetExtension(photoFile.FileName).ToLowerInvariant();

            if (!AllowedPhotoExtensions.Contains(extension))
            {
                ModelState.AddModelError("photoFile", _localizer["Val_Photo_Extension"].Value);
            }

            if (photoFile.Length > MaxPhotoBytes)
            {
                ModelState.AddModelError("photoFile", _localizer["Val_Photo_Size"].Value);
            }
        }

        private async Task<string> SavePhotoAsync(IFormFile photoFile)
        {
            var webRoot = string.IsNullOrEmpty(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;

            var targetFolder = Path.Combine(webRoot, UploadsFolder);
            Directory.CreateDirectory(targetFolder);

            var extension = Path.GetExtension(photoFile.FileName).ToLowerInvariant();
            var fileName = Guid.NewGuid().ToString("N") + extension;
            var fullPath = Path.Combine(targetFolder, fileName);

            using (var stream = new FileStream(fullPath, FileMode.Create))
            {
                await photoFile.CopyToAsync(stream);
            }

            return "/" + UploadsFolder + "/" + fileName;
        }

        private void DeleteUploadedPhoto(string? photoUrl)
        {
            if (string.IsNullOrEmpty(photoUrl) ||
                !photoUrl.StartsWith("/" + UploadsFolder + "/", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var webRoot = string.IsNullOrEmpty(_environment.WebRootPath)
                ? Path.Combine(_environment.ContentRootPath, "wwwroot")
                : _environment.WebRootPath;

            var fullPath = Path.Combine(webRoot, photoUrl.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));

            if (System.IO.File.Exists(fullPath))
            {
                System.IO.File.Delete(fullPath);
            }
        }

        private SelectList BuildSpeciesList(int? selected)
        {
            var species = _context.Species
                .AsNoTracking()
                .ToList()
                .OrderBy(s => s.LocalizedName)
                .ToList();

            return new SelectList(species, "Id", "LocalizedName", selected);
        }

        private void PopulateDropDownLists()
        {
            ViewBag.SpeciesId = BuildSpeciesList(null);
            ViewBag.Gender = new SelectList(new[]
            {
                new SelectListItem(_localizer["Gender_Male"].Value, "Male"),
                new SelectListItem(_localizer["Gender_Female"].Value, "Female")
            }, "Value", "Text");
            ViewBag.HealthStatus = new SelectList(new[]
            {
                new SelectListItem(_localizer["Health_Healthy"].Value, "Healthy"),
                new SelectListItem(_localizer["Health_UnderTreatment"].Value, "Under Treatment"),
                new SelectListItem(_localizer["Health_Recovered"].Value, "Recovered")
            }, "Value", "Text");
            ViewBag.Status = new SelectList(new[]
            {
                new SelectListItem(_localizer["Status_Available"].Value, "Available"),
                new SelectListItem(_localizer["Status_Reserved"].Value, "Reserved"),
                new SelectListItem(_localizer["Status_Adopted"].Value, "Adopted")
            }, "Value", "Text");
        }
    }
}
