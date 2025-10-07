using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using WeatherApplication.Services;
using System.ComponentModel.DataAnnotations;
using System.Threading.Tasks;

namespace WeatherApplication.Pages.Auth
{
    [AllowAnonymous]
    public class ForgotPasswordModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly ILogger<ForgotPasswordModel> _logger;

        [BindProperty]
        public InputModel Input { get; set; }

        [TempData]
        public string? StatusMessage { get; set; }

        public string? ErrorMessage { get; set; } // Added ErrorMessage property

        public class InputModel
        {
            [Required(ErrorMessage = "Email is required.")]
            [EmailAddress(ErrorMessage = "Invalid email address.")]
            public string Email { get; set; } = string.Empty;
        }
        public ForgotPasswordModel(IAuthService authService, ILogger<ForgotPasswordModel> logger)
        {
            _authService = authService;
            _logger = logger;
            Input = new InputModel(); // Initialize the Input property
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            try
            {
                await _authService.SendPasswordResetEmailAsync(Input.Email);
                StatusMessage = "success|If an account with that email exists, a password reset link has been sent.";
                return RedirectToPage("/Auth/CheckInbox", new { email = Input.Email });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to send password reset email to {Email}", Input.Email);
                ErrorMessage = ex.Message; // Set ErrorMessage property
                return Page();
            }
        }
    }
}