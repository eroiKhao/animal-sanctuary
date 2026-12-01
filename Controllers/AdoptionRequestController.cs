using AnimalSanctuary.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Localization;

namespace AnimalSanctuary.Controllers
{
    public class AdoptionRequestsController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AdoptionRequestsController(ApplicationDbContext context,
            UserManager<ApplicationUser> userManager,
            IStringLocalizer<SharedResource> localizer)
        {
            _context = context;
            _userManager = userManager;
            _localizer = localizer;
        }

        [Authorize]
        [HttpGet]
        public async Task<IActionResult> Create(int animalId)
        {
            var animal = await _context.Animals
                .Include(a => a.Species)
                .FirstOrDefaultAsync(a => a.Id == animalId);

            if (animal == null)
            {
                return NotFound();
            }

            if (animal.Status != "Available")
            {
                TempData["RequestError"] = ClosedMessage(animal);
                return RedirectToAction("Details", "Animals", new { id = animalId });
            }

            var user = await _userManager.GetUserAsync(User);
            var model = new AdoptionRequest
            {
                AnimalId = animal.Id,
                PhoneNumber = user?.PhoneNumber ?? string.Empty,
                PreferredVisitDate = DateTime.Today.AddDays(1)
            };

            ViewBag.Animal = animal;
            return View(model);
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AdoptionRequest model)
        {
            var animal = await _context.Animals
                .Include(a => a.Species)
                .FirstOrDefaultAsync(a => a.Id == model.AnimalId);

            if (animal == null)
            {
                return NotFound();
            }

            if (animal.Status != "Available")
            {
                TempData["RequestError"] = ClosedMessage(animal);
                return RedirectToAction("Details", "Animals", new { id = animal.Id });
            }

            ModelState.Remove("UserId");
            ModelState.Remove("Status");

            if (!ModelState.IsValid)
            {
                ViewBag.Animal = animal;
                return View(model);
            }

            model.UserId = _userManager.GetUserId(User)!;
            model.Status = "Pending";
            model.CreatedAt = DateTime.Now;

            _context.AdoptionRequests.Add(model);
            await _context.SaveChangesAsync();

            TempData["RequestSuccess"] =
                string.Format(_localizer["Req_Success"].Value, animal.LocalizedName);

            return RedirectToAction(nameof(MyApplications));
        }

        [Authorize]
        public async Task<IActionResult> MyApplications()
        {
            var userId = _userManager.GetUserId(User);

            var requests = await _context.AdoptionRequests
                .Include(r => r.Animal).ThenInclude(a => a!.Species)
                .Where(r => r.UserId == userId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            ViewBag.User = await _userManager.GetUserAsync(User);
            return View(requests);
        }

        [Authorize(Roles = "Manager,Administrator")]
        public async Task<IActionResult> Manage(string statusFilter)
        {
            ViewData["StatusFilter"] = statusFilter;

            var requests = _context.AdoptionRequests
                .Include(r => r.Animal).ThenInclude(a => a!.Species)
                .Include(r => r.User)
                .AsQueryable();

            if (!string.IsNullOrEmpty(statusFilter))
            {
                requests = requests.Where(r => r.Status == statusFilter);
            }

            ViewBag.PendingCount = await _context.AdoptionRequests
                .CountAsync(r => r.Status == "Pending");

            return View(await requests.OrderByDescending(r => r.CreatedAt).ToListAsync());
        }

        [Authorize(Roles = "Manager,Administrator")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UpdateStatus(int id, string decision, string? managerComment)
        {
            var request = await _context.AdoptionRequests
                .Include(r => r.Animal)
                .FirstOrDefaultAsync(r => r.Id == id);

            if (request == null)
            {
                return NotFound();
            }

            if (decision != "Approved" && decision != "Rejected")
            {
                return BadRequest();
            }

            if (!string.IsNullOrWhiteSpace(managerComment) && managerComment.Length > 500)
            {
                TempData["RequestError"] = _localizer["Val_Req_ManagerComment_Length"].Value;
                return RedirectToAction(nameof(Manage));
            }

            request.Status = decision;
            request.ManagerComment = string.IsNullOrWhiteSpace(managerComment)
                ? request.ManagerComment
                : managerComment;

            if (decision == "Approved" && request.RequestType == "Adoption"
                && request.Animal != null && request.Animal.Status == "Available")
            {
                request.Animal.Status = "Reserved";
            }

            await _context.SaveChangesAsync();

            TempData["RequestSuccess"] = decision == "Approved"
                ? _localizer["Req_Manage_ApprovedMsg"].Value
                : _localizer["Req_Manage_RejectedMsg"].Value;

            return RedirectToAction(nameof(Manage));
        }

        private string ClosedMessage(Animal animal)
        {
            var statusText = animal.Status switch
            {
                "Reserved" => _localizer["Status_Reserved"].Value,
                "Adopted" => _localizer["Status_Adopted"].Value,
                _ => _localizer["Status_Available"].Value
            };

            return string.Format(_localizer["Req_Closed"].Value, animal.LocalizedName, statusText);
        }
    }
}
