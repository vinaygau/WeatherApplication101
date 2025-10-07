// In file: Pages/Auth/Callback.cshtml.cs
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using WeatherApplication.Services;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Supabase;

using Microsoft.AspNetCore.Authorization;

namespace WeatherApplication.Pages.Auth
{
    [AllowAnonymous]
    public class CallbackModel : PageModel
    {
        private readonly IAuthService _authService;
        private readonly ILogger<CallbackModel> _logger;
        private readonly Client _supabaseClient;

        public CallbackModel(IAuthService authService, ILogger<CallbackModel> logger, Client supabaseClient)
        {
            _authService = authService;
            _logger = logger;
            _supabaseClient = supabaseClient;
        }

        public async Task<IActionResult> OnGet(string access_token, string refresh_token)
        {
            _logger.LogInformation("Callback received with Access: {Access} Refresh: {Refresh}", !string.IsNullOrEmpty(access_token), !string.IsNullOrEmpty(refresh_token));

            if (string.IsNullOrEmpty(access_token) || string.IsNullOrEmpty(refresh_token))
            {
                TempData["error"] = "Invalid authentication link. The link may have expired.";
                return RedirectToPage("/Auth/Login");
            }

            var result = await _authService.AuthenticateWithTokensAsync(access_token, refresh_token);
            _logger.LogInformation("Auth result: {Result}", result);

            if (result)
            {
                await _supabaseClient.Auth.RefreshSession(); // Force refresh to get latest user data
                _logger.LogInformation("Session refreshed, redirecting to Index.");
                return LocalRedirect("/");
            }
            
            TempData["error"] = "Authentication failed. Please try logging in again.";
            return RedirectToPage("/Auth/Login");
        }
    }
}
