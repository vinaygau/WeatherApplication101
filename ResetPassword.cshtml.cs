using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WeatherApplication.Services;

using Microsoft.AspNetCore.Authorization;

namespace WeatherApplication.Pages.Auth
{
    [AllowAnonymous]
    public class ResetPasswordModel : PageModel
    {
        // CORRECTED: Inject the interface, not the class
        private readonly IAuthService _authService;

        public ResetPasswordModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        // This is passed from the URL in the reset email
        [BindProperty(SupportsGet = true)]
        public string? AccessToken { get; set; }
        
        [TempData]
        public string? StatusMessage { get; set; }

        public class InputModel
        {
            [Required]
            [StringLength(100, MinimumLength = 8)]
            [DataType(DataType.Password)]
            public string Password { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Compare("Password", ErrorMessage = "The new password and confirmation password do not match.")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public IActionResult OnGet()
        {
            if (string.IsNullOrEmpty(AccessToken))
            {
                return RedirectToPage("/Auth/Login");
            }
            return Page();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid || string.IsNullOrEmpty(AccessToken))
            {
                return Page();
            }

            // After clicking the reset link, the user should be redirected to the Callback page,
            // which will set the session. Then, they should be redirected to the UpdatePassword page.
            // This page should primarily handle the initial redirection from the email link.
            // If we reach here, it means the user is trying to submit a form on this page,
            // which is not the intended flow for Supabase password reset.

            StatusMessage = "Password reset is handled via email link. Please check your email for the reset link.";
            return RedirectToPage("/Auth/Login");
        }
    }
}
