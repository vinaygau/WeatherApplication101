using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.Extensions.Logging;
using WeatherApplication.Models;
using WeatherApplication.Services;
 
namespace WeatherApplication.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IWeatherService _weatherService;
        private readonly ILogger<IndexModel> _logger;
 
        public IndexModel(IWeatherService weatherService, ILogger<IndexModel> logger)
        {
            _weatherService = weatherService ?? throw new ArgumentNullException(nameof(weatherService));
            _logger = logger ?? throw new ArgumentNullException(nameof(logger));
            WeatherViewModel = new WeatherViewModel();
        }
 
        [BindProperty]
        public string SearchQuery { get; set; } = "London"; // Default city
 
        public WeatherViewModel WeatherViewModel { get; set; }
 
        public async Task<IActionResult> OnGetAsync()
        {
            try
            {
                var weatherData = await _weatherService.GetWeatherAsync(SearchQuery);
                UpdateWeatherViewModel(weatherData);
            }
            catch (Exception ex)
            {
                HandleError(ex, $"Error fetching default weather data for {SearchQuery}");
            }
            return Page();
        }
 
        public async Task<IActionResult> OnPostAsync()
        {
            if (string.IsNullOrWhiteSpace(SearchQuery))
            {
                WeatherViewModel.HasError = true;
                WeatherViewModel.ErrorMessage = "Please enter a city name";
                return Page();
            }
 
            try
            {
                var weatherData = await _weatherService.GetWeatherAsync(SearchQuery);
                UpdateWeatherConditions(weatherData);
                UpdateWeatherViewModel(weatherData);
            }
            catch (Exception ex)
            {
                await HandleWeatherErrorAsync(ex);
            }
 
            return Page();
        }
 
        private void UpdateWeatherViewModel(WeatherData weatherData)
        {
            WeatherViewModel.CurrentWeather = weatherData;
            WeatherViewModel.City = weatherData.City;
            WeatherViewModel.HasError = false;
        }
 
        private void UpdateWeatherConditions(WeatherData weatherData)
        {
            if (weatherData.Temperature > 90)
            {
                weatherData.WeatherCondition = "Hot";
            }
            else if (weatherData.Temperature < 32)
            {
                weatherData.WeatherCondition = "Freezing";
            }
        }
 
        private async Task HandleWeatherErrorAsync(Exception ex)
        {
            _logger.LogError(ex, "Error fetching weather data for {City}", SearchQuery);
            WeatherViewModel.HasError = true;
            WeatherViewModel.ErrorMessage = $"Error: {ex.Message}";
 
            try
            {
                var cachedData = await _weatherService.GetLastWeatherDataAsync(SearchQuery);
                if (cachedData != null)
                {
                    cachedData.Date = DateTime.UtcNow;
                    WeatherViewModel.CurrentWeather = cachedData;
                    WeatherViewModel.ErrorMessage += " (showing cached data)";
                    _logger.LogWarning("Using cached data for {City}", SearchQuery);
                }
            }
            catch (Exception cacheEx)
            {
                _logger.LogError(cacheEx, "Error retrieving cached data for {City}", SearchQuery);
            }
        }
 
        private void HandleError(Exception ex, string message)
        {
            _logger.LogError(ex, message);
            WeatherViewModel.HasError = true;
            WeatherViewModel.ErrorMessage = "Unable to load weather data. Please try again.";
        }
 
        public string GetWeatherBackgroundClass()
        {
            if (WeatherViewModel.CurrentWeather == null)
                return "sunny";
 
            var condition = WeatherViewModel.CurrentWeather.WeatherCondition?.ToLower() ?? "";
            var isNight = WeatherViewModel.CurrentWeather.TimeOfDay?.Equals("night", StringComparison.OrdinalIgnoreCase) ?? false;
 
            if (condition.Contains("hot")) return "hot";
            if (condition.Contains("freez")) return "freezing";
            
            if (isNight && !(condition.Contains("rain") || condition.Contains("snow") || condition.Contains("thunderstorm")))
            {
                return "night";
            }
            else
            {
                return condition switch
                {
                    "clear" => isNight ? "night" : "sunny",
                    "clouds" or "cloudy" => "cloudy",
                    "rain" or "drizzle" => "rainy",
                    "snow" => "snow",
                    "thunderstorm" => "thunderstorm",
                    _ => "sunny",
                };
            }
        }
 
        public string GetWeatherIcon()
        {
            if (WeatherViewModel.CurrentWeather == null)
                return "fa-sun";
 
            var condition = WeatherViewModel.CurrentWeather.WeatherCondition?.ToLower() ?? "";
            var isNight = WeatherViewModel.CurrentWeather.TimeOfDay?.Equals("night", StringComparison.OrdinalIgnoreCase) ?? false;
 
            if (condition == "clear") return isNight ? "fa-moon" : "fa-sun";
            if (condition == "clouds" || condition == "cloudy") return "fa-cloud";
            if (condition == "rain" || condition == "drizzle") return "fa-cloud-rain";
            if (condition == "snow") return "fa-snowflake";
            if (condition == "thunderstorm") return "fa-bolt";
            if (condition == "hot") return "fa-temperature-high";
            if (condition == "freezing") return "fa-temperature-low";
            return "fa-sun";
        }
 
        public string GetIconColor(string icon)
        {
            return icon switch
            {
                "fa-sun" => "#ffc107",
                "fa-cloud-sun" => "#ff9800",
                "fa-cloud-rain" => "#2196f3",
                "fa-cloud-moon" => "#5c6bc0",
                "fa-moon" => "#5c6bc0",
                "fa-snowflake" => "#b3e5fc",
                "fa-bolt" => "#673ab7",
                "fa-temperature-high" => "#f44336",
                "fa-temperature-low" => "#4fc3f7",
                _ => "#4fc3f7"
            };
        }
    }
}
