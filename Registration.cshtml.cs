using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Supabase.Gotrue;
using Supabase.Gotrue.Exceptions; // Added this line
using System.ComponentModel.DataAnnotations;
using WeatherApplication.Services;

namespace WeatherApplication.Pages.Auth
{
    [AllowAnonymous]
    public class RegistrationModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly ILogger<RegistrationModel> _logger;

        public RegistrationModel(IAuthService authService, ILogger<RegistrationModel> logger)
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
            public string FullName { get; set; } = string.Empty;

            [Required, EmailAddress]
            public string Email { get; set; } = string.Empty;

            [Required, DataType(DataType.Password)]
            [MinLength(8, ErrorMessage = "Password must be at least 8 characters long.")]
            [RegularExpression(@"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d).+$", ErrorMessage = "Password must contain at least one lowercase letter, one uppercase letter, and one digit.")]
            public string Password { get; set; } = string.Empty;

            [Required, DataType(DataType.Password), Compare("Password")]
            public string ConfirmPassword { get; set; } = string.Empty;
        }

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            var userMetadata = new Dictionary<string, object>
            {
                { "full_name", Input.FullName }
            };

            try
            {
                var session = await _authService.SignUpAsync(Input.Email, Input.Password, userMetadata);
                if (session == null)
                {
                    ModelState.AddModelError(string.Empty, "Registration failed. Please try again.");
                    return Page();
                }

                _logger.LogInformation("User {Email} registered successfully. Redirecting to verification page.", Input.Email);
                return RedirectToPage("/Auth/VerifyEmail", new { email = Input.Email });
            }
            catch (GotrueException ex)
            {
                _logger.LogError(ex, "Supabase GotrueException during registration for {Email}.", Input.Email);
                if (ex.Message.Contains("over_email_send_rate_limit"))
                {
                    // Extract the cooldown duration from the message, e.g., "after 56 seconds."
                    var match = System.Text.RegularExpressions.Regex.Match(ex.Message, @"after (\d+) seconds");
                    if (match.Success && int.TryParse(match.Groups[1].Value, out int cooldownSeconds))
                    {
                        TempData["RateLimitMessage"] = $"You can only request this after {cooldownSeconds} seconds. Please wait before trying again.";
                        TempData["RateLimitCooldown"] = cooldownSeconds;
                    }
                    else
                    {
                        TempData["RateLimitMessage"] = "Too many registration attempts. Please wait a moment and try again.";
                    }
                }
                else
                {
                    ModelState.AddModelError(string.Empty, $"Registration failed: {ex.Message}");
                }
                return Page();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An unexpected error occurred during registration for {Email}.", Input.Email);
                ModelState.AddModelError(string.Empty, "An unexpected error occurred during registration. Please try again.");
                return Page();
            }
        }
    }
}
