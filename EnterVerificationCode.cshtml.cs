using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeatherApplication.Services;
using System.ComponentModel.DataAnnotations;
using Supabase.Gotrue;
using static Supabase.Gotrue.Constants;
using WeatherApplication.Models;
using AppConstants = WeatherApplication.Utilities.Constants;

namespace WeatherApplication.Pages.Auth
{
    [AllowAnonymous]
    public class EnterVerificationCodeModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly ILogger<EnterVerificationCodeModel> _logger;

        public EnterVerificationCodeModel(IAuthService authService, ILogger<EnterVerificationCodeModel> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        [TempData]
        public string? ErrorMessage { get; set; }

        public class InputModel
        {
            [Required]
            [EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "Token must be 6 digits.")]
            [DataType(DataType.Text)]
            public string Token { get; set; } = string.Empty;
        }

        public IActionResult OnGet()
        {
            if (TempData["Email"] is string email)
            {
                Input.Email = email;
                TempData.Keep("Email");
            }
            else
            {
                return RedirectToPage("/Auth/Login");
            }
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                if (string.IsNullOrEmpty(Input.Email))
                {
                    ModelState.AddModelError(string.Empty, "Unable to identify the user. Please log in again.");
                    return Page();
                }

                var session = await _authService.VerifyOtpAsync(Input.Email, Input.Token, AppConstants.AppOtpType.EmailVerification);

                if (session == null)
                {
                    ModelState.AddModelError(string.Empty, "Invalid token. Please try again.");
                    return Page();
                }

                await _authService.SignInToAspNetCore(session);

                _logger.LogInformation("User {Email} successfully verified with OTP.", Input.Email);
                return RedirectToPage("/Dashboard");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying OTP.");
                ModelState.AddModelError(string.Empty, "An error occurred during verification. Please try again.");
                return Page();
            }
        }
    }
}
