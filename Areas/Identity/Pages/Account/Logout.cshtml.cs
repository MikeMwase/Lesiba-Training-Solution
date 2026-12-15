using Lesiba.TrainingSolution.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Identity;

namespace Lesiba.TrainingSolution.Areas.Identity.Pages.Account;

public class LogoutModel(SignInManager<LesibaUser> signInManager) : PageModel
{
    public IActionResult OnGet()
    {
        // Signing out is intentionally handled by POST to protect against cross-site requests.
        return Redirect("~/");
    }

    public async Task<IActionResult> OnPostAsync()
    {
        await signInManager.SignOutAsync();
        return Redirect("~/");
    }
}
