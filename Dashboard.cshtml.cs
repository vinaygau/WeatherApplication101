
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using WeatherApplication.Models;
using WeatherApplication.Services;

namespace WeatherApplication.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly ILogger<DashboardModel> _logger;
        private readonly IWeatherService _weatherService;

        public DashboardModel(ILogger<DashboardModel> logger, IWeatherService weatherService)
        {
            _logger = logger;
            _weatherService = weatherService;
        }

        [BindProperty(SupportsGet = true)]
        public string? SearchQuery { get; set; }

        public WeatherData? WeatherData { get; set; }
        public string? ErrorMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            // Use a default city if no search query is provided
            var cityToSearch = string.IsNullOrWhiteSpace(SearchQuery) ? "New York" : SearchQuery;

            try
            {
                // For now, userId is passed as null. You can integrate user management later.
                WeatherData = await _weatherService.GetWeatherAsync(cityToSearch);
            }
            catch (System.Exception ex)
            {
                _logger.LogError(ex, "Error getting weather data for {City}", cityToSearch);
                ErrorMessage = $"Could not retrieve weather data for '{cityToSearch}'. Please try another city or check the logs.";
                // We can still render the page, but show an error message.
            }

            return Page();
        }
    }
}
