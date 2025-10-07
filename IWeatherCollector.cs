using System.Threading.Tasks;
using WeatherApplication.Models;
 
namespace WeatherApplication.Services
{
    public interface IWeatherCollector
    {
        Task<WeatherApiResponse> GetWeatherDataAsync(string city);
    }
}
