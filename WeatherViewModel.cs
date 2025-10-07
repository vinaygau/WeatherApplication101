using WeatherApplication.Models;
 
namespace WeatherApplication.Models
{
    public class WeatherViewModel
    {
        public WeatherData? CurrentWeather { get; set; }
        public string? City { get; set; }
        public bool HasError { get; set; }
        public string? ErrorMessage { get; set; }
    }
}
