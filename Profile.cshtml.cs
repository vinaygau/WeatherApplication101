using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Supabase.Gotrue;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WeatherApplication.Services;

namespace WeatherApplication.Pages.Auth
{
    public class ProfileModel : PageModel
    {
        // CORRECTED: Inject the interface, not the class
        private readonly IAuthService _authService;

        public ProfileModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [TempData]
        public string? StatusMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [Display(Name = "Full name")]
            public string FullName { get; set; } = string.Empty;

            [Required]
            [EmailAddress]
            [Display(Name = "Email")]
            public string Email { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Current Password")]
            public string? CurrentPassword { get; set; }

            [DataType(DataType.Password)]
            [StringLength(100, MinimumLength = 8)]
            [Display(Name = "New password")]
            public string? NewPassword { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Confirm new password")]
            [Compare("NewPassword", ErrorMessage = "The new password and confirmation password do not match.")]
            public string? ConfirmPassword { get; set; }
        }

        public async Task<IActionResult> OnGetAsync()
        {
            var user = await _authService.GetUserAsync();
            if (user == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            Input.FullName = user.UserMetadata?["full_name"]?.ToString() ?? string.Empty;
            Input.Email = user.Email ?? string.Empty;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var user = await _authService.GetUserAsync();
            if (user == null)
            {
                return RedirectToPage("/Auth/Login");
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // --- UPDATE PROFILE ---
            var profileResult = await _authService.UpdateProfileAsync(Input.FullName, Input.Email);
            if (profileResult == null)
            {
                ErrorMessage = "An error occurred while updating your profile.";
                return Page();
            }

            // --- UPDATE PASSWORD (only if a new password is provided) ---
            if (!string.IsNullOrEmpty(Input.NewPassword))
            {
                if (string.IsNullOrEmpty(Input.CurrentPassword))
                {
                    ModelState.AddModelError("Input.CurrentPassword", "Current password is required to set a new one.");
                    return Page();
                }

                // CORRECTED: Call the renamed 'UpdatePasswordAsync' method with the correct parameters
                var passwordResult = await _authService.UpdatePasswordAsync(Input.NewPassword);
                if (passwordResult == null)
                {
                    ErrorMessage = "Failed to update password. Please check your current password.";
                    return Page();
                }
            }

            StatusMessage = "Your profile has been successfully updated.";
            return RedirectToPage();
        }
    }
}
