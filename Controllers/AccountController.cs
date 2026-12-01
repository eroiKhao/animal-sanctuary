using System.ComponentModel.DataAnnotations;
using AnimalSanctuary.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;

namespace AnimalSanctuary.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IStringLocalizer<SharedResource> _localizer;

        public AccountController(UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IStringLocalizer<SharedResource> localizer)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _localizer = localizer;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email,
                Email = model.Email,
                PhoneNumber = model.PhoneNumber,
                FirstName = model.FirstName,
                LastName = model.LastName,
                RegistrationDate = DateTime.Now
            };

            var result = await _userManager.CreateAsync(user, model.Password);

            if (result.Succeeded)
            {
                await _userManager.AddToRoleAsync(user, "User");
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }

            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }

            return View(model);
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);

            if (result.Succeeded)
            {
                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }
                return RedirectToAction("Index", "Home");
            }

            ModelState.AddModelError(string.Empty, _localizer["Login_Invalid"].Value);
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }

        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }
    }

    public class RegisterViewModel
    {
        [Display(Name = "Acc_FirstName", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Acc_FirstName_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(50, MinimumLength = 2,
            ErrorMessageResourceName = "Val_Acc_Name_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression(@"^[A-Za-z\u0400-\u04FF\s\-']+$",
            ErrorMessageResourceName = "Val_Acc_Name_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string FirstName { get; set; } = string.Empty;

        [Display(Name = "Acc_LastName", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Acc_LastName_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(50, MinimumLength = 2,
            ErrorMessageResourceName = "Val_Acc_Name_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        [RegularExpression(@"^[A-Za-z\u0400-\u04FF\s\-']+$",
            ErrorMessageResourceName = "Val_Acc_Name_Regex",
            ErrorMessageResourceType = typeof(SharedResource))]
        public string LastName { get; set; } = string.Empty;

        [Display(Name = "Acc_Email", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Acc_Email_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [EmailAddress(ErrorMessageResourceName = "Val_Acc_Email_Invalid",
            ErrorMessageResourceType = typeof(SharedResource))]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Acc_Phone", ResourceType = typeof(SharedResource))]
        [Phone(ErrorMessageResourceName = "Val_Acc_Phone_Invalid",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(30)]
        public string? PhoneNumber { get; set; }

        [Display(Name = "Acc_Password", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Acc_Password_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [StringLength(100, MinimumLength = 8,
            ErrorMessageResourceName = "Val_Acc_Password_Length",
            ErrorMessageResourceType = typeof(SharedResource))]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Acc_ConfirmPassword", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Acc_Confirm_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [Compare(nameof(Password),
            ErrorMessageResourceName = "Val_Acc_Confirm_Compare",
            ErrorMessageResourceType = typeof(SharedResource))]
        [DataType(DataType.Password)]
        public string ConfirmPassword { get; set; } = string.Empty;
    }

    public class LoginViewModel
    {
        [Display(Name = "Acc_Email", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Acc_Email_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [EmailAddress(ErrorMessageResourceName = "Val_Acc_Email_Invalid",
            ErrorMessageResourceType = typeof(SharedResource))]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = string.Empty;

        [Display(Name = "Acc_Password", ResourceType = typeof(SharedResource))]
        [Required(ErrorMessageResourceName = "Val_Acc_Password_Required",
            ErrorMessageResourceType = typeof(SharedResource))]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Acc_RememberMe", ResourceType = typeof(SharedResource))]
        public bool RememberMe { get; set; }
    }
}
