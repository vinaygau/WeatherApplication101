using System.Threading.Tasks;
using WeatherApplication.Models;
 
namespace WeatherApplication.Services
{
    public interface IWeatherService
    {
        Task<WeatherData> GetWeatherAsync(string city);
        Task SaveWeatherDataAsync(WeatherData data);
        Task<WeatherData?> GetLastWeatherDataAsync(string city);
    }
}
