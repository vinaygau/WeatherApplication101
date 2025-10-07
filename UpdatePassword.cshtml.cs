// In file: Pages/Auth/UpdatePassword.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;
using WeatherApplication.Services;

namespace WeatherApplication.Pages.Auth
{
    public class UpdatePasswordModel : PageModel
    {
        private readonly IAuthService _authService; // Inject the interface

        public UpdatePasswordModel(IAuthService authService) // Corrected constructor
        {
            _authService = authService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [TempData]
        public string? StatusMessage { get; set; }

        public class InputModel
        {
            [Required]
            [DataType(DataType.Password)]
            [Display(Name = "Current Password")]
            public string CurrentPassword { get; set; } = string.Empty;

            [Required]
            [StringLength(100, MinimumLength = 8)]
            [DataType(DataType.Password)]
            [Display(Name = "New Password")]
            public string NewPassword { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Compare("NewPassword")]
            [Display(Name = "Confirm New Password")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid) return Page();

            var result = await _authService.UpdatePasswordAsync(Input.NewPassword);

            if (result != null)
            {
                StatusMessage = "Your password has been updated successfully.";
                return RedirectToPage(); // Redirect to clear form and show TempData message
            }

            ModelState.AddModelError(string.Empty, "Password update failed. Please check if your current password is correct.");
            return Page();
        }
    }
}
