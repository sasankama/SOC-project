using AgriConnect.Web.Authorization;
using AgriConnect.Web.Data;
using AgriConnect.Web.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace AgriConnect.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AccountController> _logger;

        public AccountController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AccountController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _logger = logger;
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
        {
            return View(new LoginViewModel { ReturnUrl = returnUrl });
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _signInManager.PasswordSignInAsync(
                model.Email.Trim(), model.Password, model.RememberMe, lockoutOnFailure: true);

            if (result.Succeeded)
            {
                var user = await _userManager.FindByEmailAsync(model.Email.Trim());
                if (user == null)
                {
                    await _signInManager.SignOutAsync();
                    ModelState.AddModelError(string.Empty, "This account could not be loaded. Please contact an administrator.");
                    return View(model);
                }

                if (!string.IsNullOrWhiteSpace(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
                {
                    return LocalRedirect(model.ReturnUrl);
                }

                var roles = await _userManager.GetRolesAsync(user);
                if (roles.Contains(AppRoles.Farmer))
                {
                    return RedirectToAction("Index", "Farmer");
                }
                if (roles.Contains(AppRoles.Supplier))
                {
                    return RedirectToAction("Index", "Supplier");
                }
                if (roles.Contains(AppRoles.Officer))
                {
                    return RedirectToAction("Verifications", "Officer");
                }
                if (roles.Contains(AppRoles.Administrator))
                {
                    return RedirectToAction(nameof(CreateStaff));
                }

                await _signInManager.SignOutAsync();
                ModelState.AddModelError(string.Empty, "This account has no application role. Contact an administrator.");
                return View(model);
            }

            if (result.IsLockedOut)
            {
                ModelState.AddModelError(string.Empty, "This account is temporarily locked after too many failed attempts. Try again later.");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Invalid email or password.");
            }

            return View(model);
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult Register()
        {
            return View(new RegisterViewModel());
        }

        [AllowAnonymous]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model)
        {
            if (model.Role is not AppRoles.Farmer and not AppRoles.Supplier)
            {
                ModelState.AddModelError(nameof(model.Role), "Choose Farmer or Supplier.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                AddIdentityErrors(createResult);
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!roleResult.Succeeded)
            {
                var deleteResult = await _userManager.DeleteAsync(user);
                AddIdentityErrors(roleResult);
                if (!deleteResult.Succeeded)
                {
                    _logger.LogError("Could not remove user {Email} after role assignment failed: {Errors}",
                        user.Email, string.Join("; ", deleteResult.Errors.Select(error => error.Description)));
                    ModelState.AddModelError(string.Empty, "Account setup failed. Contact an administrator before trying again.");
                }
                return View(model);
            }

            await _signInManager.SignInAsync(user, isPersistent: false);
            return RedirectToRoleHome(model.Role);
        }

        [Authorize(Roles = AppRoles.Administrator)]
        [HttpGet]
        public IActionResult CreateStaff()
        {
            return View(new CreateStaffViewModel());
        }

        [Authorize(Roles = AppRoles.Administrator)]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateStaff(CreateStaffViewModel model)
        {
            if (model.Role is not AppRoles.Officer and not AppRoles.Administrator)
            {
                ModelState.AddModelError(nameof(model.Role), "Choose Officer or Administrator.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var user = new ApplicationUser
            {
                UserName = model.Email.Trim(),
                Email = model.Email.Trim(),
                EmailConfirmed = true
            };

            var createResult = await _userManager.CreateAsync(user, model.Password);
            if (!createResult.Succeeded)
            {
                AddIdentityErrors(createResult);
                return View(model);
            }

            var roleResult = await _userManager.AddToRoleAsync(user, model.Role);
            if (!roleResult.Succeeded)
            {
                var deleteResult = await _userManager.DeleteAsync(user);
                AddIdentityErrors(roleResult);
                if (!deleteResult.Succeeded)
                {
                    _logger.LogError("Could not remove staff user {Email} after role assignment failed: {Errors}",
                        user.Email, string.Join("; ", deleteResult.Errors.Select(error => error.Description)));
                    ModelState.AddModelError(string.Empty, "Account setup failed. Contact an administrator before trying again.");
                }
                return View(model);
            }

            TempData["SuccessMessage"] = $"{model.Role} account {user.Email} was created. Share the temporary password securely.";
            return RedirectToAction(nameof(CreateStaff));
        }

        [AllowAnonymous]
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        [Authorize]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            return RedirectToAction(nameof(Login));
        }

        private IActionResult RedirectToRoleHome(string role)
        {
            return role switch
            {
                AppRoles.Farmer => RedirectToAction("Index", "Farmer"),
                AppRoles.Supplier => RedirectToAction("Index", "Supplier"),
                AppRoles.Officer => RedirectToAction("Verifications", "Officer"),
                AppRoles.Administrator => RedirectToAction(nameof(CreateStaff)),
                _ => RedirectToAction(nameof(AccessDenied))
            };
        }

        private void AddIdentityErrors(IdentityResult result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(string.Empty, error.Description);
            }
        }
    }
}
