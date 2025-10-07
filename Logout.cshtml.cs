using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Threading.Tasks;
using WeatherApplication.Services;

using Microsoft.AspNetCore.Authorization;

namespace WeatherApplication.Pages.Auth
{
    [AllowAnonymous]
    public class LogoutModel : PageModel
    {
        private readonly IAuthService _authService;

        public LogoutModel(IAuthService authService)
        {
            _authService = authService;
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await _authService.LogoutAsync();
            await HttpContext.SignOutAsync();
            return RedirectToPage("/Auth/Login");
        }
    }
}
