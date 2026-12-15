using System.ComponentModel.DataAnnotations;
using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Lesiba.TrainingSolution.Areas.Identity.Pages.Account;

public class LoginModel(
    SignInManager<LesibaUser> signInManager,
    UserManager<LesibaUser> userManager,
    ILogger<LoginModel> logger) : PageModel
{
    [BindProperty]
    public InputModel Input { get; set; } = new();

    public string? ReturnUrl { get; set; }

    public sealed class InputModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        public bool RememberMe { get; set; }
    }

    public void OnGet(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;
    }

    public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
    {
        ReturnUrl = returnUrl;

        if (!ModelState.IsValid)
            return Page();

        var user = await userManager.FindByEmailAsync(Input.Email);
        if (user is null || !user.IsActive)
        {
            logger.LogWarning("Identity login rejected for an unknown or inactive Lesiba account.");
            ModelState.AddModelError(string.Empty, "Invalid sign-in attempt.");
            return Page();
        }

        var result = await signInManager.PasswordSignInAsync(
            Input.Email,
            Input.Password,
            Input.RememberMe,
            lockoutOnFailure: false);

        if (result.Succeeded)
        {
            logger.LogInformation("Lesiba Identity user {UserId} logged in.", user.Id);

            if (!string.IsNullOrWhiteSpace(returnUrl) && Url.IsLocalUrl(returnUrl))
                return LocalRedirect(returnUrl);

            return LocalRedirect("/Dashboard");
        }

        if (result.RequiresTwoFactor)
        {
            logger.LogWarning("Two-factor authentication is required for Lesiba user {UserId}.", user.Id);
            ModelState.AddModelError(string.Empty, "Additional authentication is required for this account.");
        }
        else if (result.IsLockedOut)
        {
            logger.LogWarning("Lesiba Identity user {UserId} is locked out.", user.Id);
            ModelState.AddModelError(string.Empty, "Account temporarily locked. Try again later.");
        }
        else
        {
            logger.LogWarning("Invalid password supplied for Lesiba Identity user {UserId}.", user.Id);
            ModelState.AddModelError(string.Empty, "Invalid sign-in attempt.");
        }

        return Page();
    }
}
