using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using WeatherApplication.Models;
using WeatherApplication.Services;
using System.Threading.Tasks;
using AppConstants = WeatherApplication.Utilities.Constants;

namespace WeatherApplication.Pages.Auth
{
    public class VerifyEmailModel : PageModel
    {
        private readonly IAuthService _authService;

        public VerifyEmailModel(IAuthService authService)
        {
            _authService = authService;
        }

        [BindProperty]
        public InputModel Input { get; set; } = default!;

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = default!;

            [Required]
            [Display(Name = "Confirmation Code")]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "Confirmation code must be 6 digits.")]
            [DataType(DataType.Text)]
            public string ConfirmationCode { get; set; } = string.Empty;
        }

        [TempData]
        public string? SuccessMessage { get; set; }

        [TempData]
        public string? ErrorMessage { get; set; }

        public IActionResult OnGet(string email)
        {
            if (string.IsNullOrEmpty(email))
            {
                return RedirectToPage("/Auth/Registration");
            }
            Input = new InputModel { Email = email };
            return Page();
        }

        public async Task<IActionResult> OnPostVerifyCodeAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                var success = await _authService.VerifyEmailWithCodeAsync(Input.Email, Input.ConfirmationCode);
                if (success)
                {
                    SuccessMessage = "Email successfully verified! Redirecting to main page...";
                    return Redirect("http://localhost:5001");
                }
                else
                {
                    ErrorMessage = "Invalid confirmation code or email. Please try again.";
                    return Page();
                }
            }
            catch (Exception ex)
            {
                ErrorMessage = $"An error occurred during verification: {ex.Message}";
                return Page();
            }
        }

        public async Task<IActionResult> OnPostResendConfirmationEmailAsync()
        {
            if (string.IsNullOrEmpty(Input.Email))
            {
                ModelState.AddModelError(string.Empty, "Email is required to resend confirmation email.");
                return Page();
            }

            var success = await _authService.ResendConfirmationEmailAsync(Input.Email);
            if (success)
            {
                SuccessMessage = "A new confirmation email has been sent to your email.";
            }
            else
            {
                ErrorMessage = "Failed to resend confirmation email. Please try again.";
            }
            return Page();
        }
    }
}
