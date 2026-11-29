/*
Author: Maxime Aubin
Purpose of code: handles the accounts
*/

using Microsoft.AspNetCore.Mvc;
using ElementMarketApp.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authorization;
using ElementMarketApp.ViewModels;

namespace ElementMarketApp.Controllers
{
    /// <summary>
    /// handles the accounts so like reigstering a new user, logging in and out
    /// </summary>
    /// <param name="userManager">identity used to create and find users</param>
    /// <param name="signInManager">identity used to sign users in and out</param>
    [AllowAnonymous]
    public class AccountController(UserManager<User> userManager, SignInManager<User> signInManager) : Controller
    {
        /// <summary>identity used to create users</summary>
        private readonly UserManager<User> _userManager = userManager;

        /// <summary>identity used to sign users in and out.</summary>
        private readonly SignInManager<User> _signInManager = signInManager;

        /// <summary>
        /// this shows the empty registration form
        /// </summary>
        /// <returns>the register view</returns>
        [HttpGet]
        public IActionResult Register() => View();

        /// <summary>
        /// creates a new account and signs the user in automatically
        /// </summary>
        /// <param name="vm">the registration form data (name, email, passwrd)</param>
        /// <returns>the home page on sucess, if not then an error on the register</returns>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);

            var user = new User { UserName = vm.Email, Email = vm.Email, Name = vm.DisplayName };
            var result = await _userManager.CreateAsync(user, vm.Password);
            if (result.Succeeded)
            {
                await _signInManager.SignInAsync(user, isPersistent: false);
                return RedirectToAction("Index", "Home");
            }
            foreach (var e in result.Errors) ModelState.AddModelError("", e.Description);
            return View(vm);
        }

        /// <summary>
        /// shows the login form
        /// </summary>
        /// <returns>the login view</returns>
        [HttpGet]
        public IActionResult Login() => View();

        /// <summary>
        /// checks the email and password and signs the user in, if wrong then user tries again
        /// </summary>
        /// <param name="vm">the login form data</param>
        /// <returns>the home page if success, if not then an error on the login view</returns>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel vm)
        {
            if (!ModelState.IsValid) return View(vm);
            var result = await _signInManager.PasswordSignInAsync(vm.Email, vm.Password, vm.RememberMe, false);
            if (result.Succeeded) return RedirectToAction("Index", "Home");
            ModelState.AddModelError("", "Invalid login attempt.");
            return View(vm);
        }

        /// <summary>
        /// signs the current user out
        /// </summary>
        /// <returns>the home page redirect</returns>
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction("Index", "Home");
        }
    }
}
