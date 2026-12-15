using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace Lesiba.TrainingSolution.Controllers;

public class AccountController(
    SignInManager<LesibaUser> signInManager,
    UserManager<LesibaUser> userManager,
    ILogger<AccountController> logger) : Controller
{
    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginInput model, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (!ModelState.IsValid)
            return View(model);

        // Keep Lesiba's active-account protection while following Thuto's
        // email/password SignInManager authentication pattern.
        var user = await userManager.FindByEmailAsync(model.Email);
        if (user is null || !user.IsActive)
        {
            logger.LogWarning("Login rejected for an unknown or inactive Lesiba account.");
            ModelState.AddModelError(string.Empty, "Invalid sign-in attempt.");
            return View(model);
        }

        var result = await signInManager.PasswordSignInAsync(
            model.Email,
            model.Password,
            model.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            logger.LogInformation("Lesiba user {UserId} logged in successfully.", user.Id);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return RedirectToAction("Index", "Dashboard");
        }

        if (result.RequiresTwoFactor)
        {
            logger.LogWarning("Two-factor authentication is required for Lesiba user {UserId}.", user.Id);
            ModelState.AddModelError(string.Empty, "Additional authentication is required for this account.");
        }
        else if (result.IsLockedOut)
        {
            logger.LogWarning("Login attempt blocked because Lesiba user {UserId} is locked out.", user.Id);
            ModelState.AddModelError(string.Empty, "Account temporarily locked. Try again later.");
        }
        else
        {
            logger.LogWarning("Invalid password supplied for Lesiba user {UserId}.", user.Id);
            ModelState.AddModelError(string.Empty, "Invalid sign-in attempt.");
        }

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await signInManager.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();
}

public class LoginInput
{
    [Required]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}