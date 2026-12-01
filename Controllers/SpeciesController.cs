using AnimalSanctuary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AnimalSanctuary.Controllers
{
    public class SpeciesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public SpeciesController(ApplicationDbContext context,
            IStringLocalizer<SharedResource> localizer)
        {
            _context = context;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            ViewBag.AnimalCounts = _context.Animals
                .GroupBy(a => a.SpeciesId)
                .ToDictionary(g => g.Key, g => g.Count());

            return View(_context.Species.ToList()
                .OrderBy(s => s.LocalizedName)
                .ToList());
        }

        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var species = _context.Species.Find(id);
            if (species == null)
            {
                return NotFound();
            }

            ViewBag.AnimalCounts = _context.Animals
                .GroupBy(a => a.SpeciesId)
                .ToDictionary(g => g.Key, g => g.Count());

            return View(species);
        }

        [Authorize(Roles = "Manager,Administrator")]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Administrator")]
        public IActionResult Create(Species species)
        {
            if (ModelState.IsValid)
            {
                _context.Species.Add(species);
                _context.SaveChanges();

                return RedirectToAction(nameof(Index));
            }

            return View(species);
        }

        [Authorize(Roles = "Manager,Administrator")]
        public IActionResult Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var species = _context.Species.Find(id);
            if (species == null)
            {
                return NotFound();
            }

            return View(species);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Administrator")]
        public IActionResult Edit(int id, Species species)
        {
            if (id != species.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Species.Update(species);
                    _context.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!_context.Species.Any(s => s.Id == species.Id))
                    {
                        return NotFound();
                    }
                    throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(species);
        }

        [Authorize(Roles = "Manager,Administrator")]
        public IActionResult Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var species = _context.Species.Find(id);
            if (species == null)
            {
                return NotFound();
            }

            ViewBag.AnimalCounts = _context.Animals
                .GroupBy(a => a.SpeciesId)
                .ToDictionary(g => g.Key, g => g.Count());

            return View(species);
        }

        [HttpPost]
        [ActionName("Delete")]
        [ValidateAntiForgeryToken]
        [Authorize(Roles = "Manager,Administrator")]
        public IActionResult DeleteConfirmed(int id)
        {
            var species = _context.Species.Find(id);
            if (species != null)
            {
                try
                {
                    _context.Species.Remove(species);
                    _context.SaveChanges();
                }
                catch (DbUpdateException)
                {
                    ModelState.AddModelError(string.Empty, _localizer["Species_DeleteRefused"].Value);

                    ViewBag.AnimalCounts = _context.Animals
                        .GroupBy(a => a.SpeciesId)
                        .ToDictionary(g => g.Key, g => g.Count());

                    return View(species);
                }
            }

            return RedirectToAction(nameof(Index));
        }
    }
}
