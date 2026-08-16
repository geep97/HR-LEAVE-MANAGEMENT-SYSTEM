using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using HR_Leave_Management_System.Models;
using HR_Leave_Management_System.Models.ViewModel;

namespace HR_Leave_Management_System.Controllers
{
    public class AccountController : Controller
    {
        private readonly SignInManager<ApplicationUser> _signInManager;

        public AccountController(
            SignInManager<ApplicationUser> signInManager)
        {
            _signInManager = signInManager;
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


            if (result.Succeeded)
            {
                return RedirectToAction(
                    "Index",
                    "Home");
            }


            ModelState.AddModelError(
                string.Empty,
                "Invalid login attempt.");

            return View(model);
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