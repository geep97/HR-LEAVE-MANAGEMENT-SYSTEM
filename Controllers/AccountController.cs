using HR_Leave_Management_System.Models;
using HR_Leave_Management_System.Models.ViewModel;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace HR_Leave_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;

        public AccountController(
            SignInManager<ApplicationUser> signInManager,
            UserManager<ApplicationUser> userManager)
        {
            _signInManager = signInManager;
            _userManager = userManager;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View(new LoginViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(
            LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result =
                await _signInManager.PasswordSignInAsync(
                    model.Email,
                    model.Password,
                    false,
                    false);

            if (!result.Succeeded)
            {
                ModelState.AddModelError(
                    string.Empty,
                    "Invalid login attempt.");

                return View(model);
            }

            var user =
                await _userManager.FindByEmailAsync(
                    model.Email);

            if (user == null)
            {
                await _signInManager.SignOutAsync();

                ModelState.AddModelError(
                    string.Empty,
                    "Unable to load user account.");

                return View(model);
            }

            if (await _userManager.IsInRoleAsync(
                    user,
                    "Supervisor"))
            {
                return RedirectToAction(
                    "Index",
                    "Supervisor");
            }

            if (await _userManager.IsInRoleAsync(
                    user,
                    "HOD"))
            {
                return RedirectToAction(
                    "Index",
                    "HOD");
            }

            if (await _userManager.IsInRoleAsync(
                    user,
                    "HR"))
            {
                return RedirectToAction(
                    "Index",
                    "HR");
            }

            if (await _userManager.IsInRoleAsync(
                    user,
                    "Admin"))
            {
                return RedirectToAction(
                    "Index",
                    "Admin");
            }

            return RedirectToAction(
                "Index",
                "Home");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();

            return RedirectToAction(
                "Login",
                "Account");
        }
    }
}