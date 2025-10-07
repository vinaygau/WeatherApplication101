using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using WeatherApplication.Models;
 
namespace WeatherApplication.Services
{
    public interface IMongoDBService
    {
        Task CreateWeatherDataAsync(WeatherData weatherData);
        Task<WeatherData> GetWeatherDataByIdAsync(string id);
        Task<List<WeatherData>> GetWeatherDataByCityAsync(string city);
        Task<WeatherData> GetLatestWeatherDataByCityAsync(string city);
        Task<List<WeatherData>> GetAllWeatherDataAsync();
        Task UpdateWeatherDataAsync(string id, WeatherData weatherData);
        Task DeleteWeatherDataAsync(string id);
        Task DeleteAllWeatherDataForCityAsync(string city);
        Task<List<WeatherData>> GetWeatherDataByDateRangeAsync(DateTime
startDate, DateTime endDate);
        Task<List<string>> GetAllCitiesAsync();
        Task CreateIndexesAsync();
    }
}
