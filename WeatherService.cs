using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using Newtonsoft.Json;
using WeatherApplication.Models;
 
namespace WeatherApplication.Services
{
    public class WeatherService : IWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly IMongoCollection<WeatherData> _weatherCollection;
        private readonly string _apiKey;
        private readonly ILogger<WeatherService> _logger;
 
        public WeatherService(
            HttpClient httpClient,
            IMongoClient mongoClient,
            IConfiguration config,
            ILogger<WeatherService> logger)
        {
            _httpClient = httpClient ?? throw new
ArgumentNullException(nameof(httpClient));
            _logger = logger ?? throw new
ArgumentNullException(nameof(logger));
            _apiKey = config["WeatherApi:Key"] ?? throw new
InvalidOperationException("Weather API Key is missing");
            
            var database = mongoClient.GetDatabase("WeatherDB");
            _weatherCollection =
database.GetCollection<WeatherData>("WeatherData");
        }
 
        public async Task<WeatherData> GetWeatherAsync(string city)
        {
            if (string.IsNullOrWhiteSpace(city))
            {
                throw new ArgumentException("City name cannot be empty", nameof(city));
            }
 
            try
            {
                var encodedCity = Uri.EscapeDataString(city);
                var url = $"https://api.weatherapi.com/v1/forecast.json?key={_apiKey}&q={encodedCity}&days=3&aqi=no&alerts=no";
                
                var response = await _httpClient.GetAsync(url);
                
                if (response.StatusCode == HttpStatusCode.Unauthorized)
                {
                    _logger.LogError("Unauthorized access to WeatherAPI.com. Invalid API key.");
                    throw new Exception("Invalid API key - please check your Weather API configuration");
                }
 
                response.EnsureSuccessStatusCode();
 
                var content = await response.Content.ReadAsStringAsync();
                var apiData = JsonConvert.DeserializeObject<WeatherApiResponse>(content)
                    ?? throw new Exception("Failed to deserialize WeatherAPI.com response");
 
                if (apiData.Error != null)
                {
                    _logger.LogWarning("WeatherAPI.com error for {City}: {Error}", city, apiData.Error.Message);
                    return await FallbackToCachedData(city);
                }
 
                var weatherData = MapApiResponseToWeatherData(apiData,
city);
                await SaveWeatherDataAsync(weatherData);
                
                return weatherData;
            }
            catch (HttpRequestException httpEx)
            {
                _logger.LogError(httpEx, "HTTP error fetching weather data for {City}", city);
                return await FallbackToCachedData(city);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error fetching weather for {City}", city);
                throw;
            }
        }
 
        public async Task SaveWeatherDataAsync(WeatherData data)
        {
            try
            {
                if (data == null)
                {
                    throw new ArgumentNullException(nameof(data));
                }
 
                await _weatherCollection.InsertOneAsync(data);
                _logger.LogInformation("Saved weather data for {City} at {Date}", data.City, data.Date);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving weather data for {City}", data?.City ?? "unknown");
                throw new Exception("Failed to save weather data", ex);
            }
        }
 
        public async Task<WeatherData?> GetLastWeatherDataAsync(string city)
        {
            try
            {
                var filter = Builders<WeatherData>.Filter.Eq(w => w.City,
city);
                var sort = Builders<WeatherData>.Sort.Descending(w =>
w.Date);
                return await
_weatherCollection.Find(filter).Sort(sort).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving cached weather data for {City}", city);
                return null;
            }
        }
 
        private WeatherData MapApiResponseToWeatherData(WeatherApiResponse apiData, string city)
        {
            var location = apiData.Location ?? throw new
Exception("Location data missing from API response");
            var current = apiData.Current ?? throw new Exception("Current weather data missing from API response");
            var forecast = apiData.Forecast ?? throw new Exception("Forecast data missing from API response");
            var forecastDays = forecast.ForecastDay ?? new
List<ForecastDayData>();
            var firstForecastDay = forecastDays.FirstOrDefault();
            
            var dayData = firstForecastDay?.Day ?? new DayData();
            var astroData = firstForecastDay?.Astro ?? new AstroData();
            var conditionData = current.Condition ?? new ConditionData();
 
            return new WeatherData
            {
                City = location.Name ?? city,
                Country = location.Country ?? "Unknown",
                Temperature = current.TempF,
                FeelsLike = current.FeelslikeF,
                DayMaxTemp = dayData.MaxTempF,
                Humidity = current.Humidity,
                DewPoint = CalculateDewPoint(current.TempF,
current.Humidity),
                Pressure = (int)current.PressureMb,
                WindSpeed = current.WindMph,
                WindDirection = current.WindDir ?? "Unknown",
                UVIndex = current.Uv,
                WeatherCondition = conditionData.Text ?? "Clear",
                TimeOfDay = current.IsDay == 1 ? "Day" : "Night",
                Date = location.LocaltimeEpoch > 0 ? DateTimeOffset.FromUnixTimeSeconds(location.LocaltimeEpoch).UtcDateTime : DateTime.UtcNow,
                Sunrise = TryParseDateTime(astroData.Sunrise, DateTime.UtcNow),
                Sunset = TryParseDateTime(astroData.Sunset, DateTime.UtcNow),
                UVDescription = GetUVDescription(current.Uv),
                PressureDescription = current.PressureMb > 1013 ? "High" : "Low",
                WindDescription = GetWindDescription(current.WindMph),
                AirPollution = current.AirQuality?.UsEpaIndex ?? 0,
                AirQualityDescription = GetAirQualityDescription(current.AirQuality?.UsEpaIndex ?? 0),
                HourlyForecast = firstForecastDay?.Hour?
                    .Where(h => !string.IsNullOrEmpty(h.Time))
                    .Select(h => new HourlyForecast
                    {
                        Time = SafeParseDateTime(h.Time, "hh:mm tt"),
                        Temperature = h.TempF,
                        Icon = MapWeatherToIcon(h.Condition?.Text ?? "")
                    })
                    .ToList() ?? new List<HourlyForecast>(),
                TomorrowHourlyForecast = (forecastDays.Count > 1 ?
                    forecastDays[1].Hour?
                        .Where(h => !string.IsNullOrEmpty(h.Time))
                        .Select(h => new HourlyForecast
                        {
                            Time = SafeParseDateTime(h.Time, "hh:00 tt"),
                            Temperature = h.TempF,
                            Icon = MapWeatherToIcon(h.Condition?.Text ?? "")
                        })
                        .ToList() : new List<HourlyForecast>()) ?? new List<HourlyForecast>(),
                WeeklyForecast = forecastDays.Skip(1)
                    .Where(fd => !string.IsNullOrEmpty(fd.Date))
                    .Select(fd => new DailyForecast
                    {
                        Day = SafeParseDateTime(fd.Date, "dddd"),
                        HighTemp = fd.Day?.MaxTempF ?? 0,
                        LowTemp = fd.Day?.MinTempF ?? 0,
                        Condition = fd.Day?.Condition?.Text ?? "Clear",
                        Icon = MapWeatherToIcon(fd.Day?.Condition?.Text ?? "")
                    })
                    .ToList() ?? new List<DailyForecast>()
            };
        }
 
        private async Task<WeatherData> FallbackToCachedData(string city)
        {
            var lastData = await GetLastWeatherDataAsync(city);
            if (lastData != null)
            {
                lastData.Date = DateTime.UtcNow;
                _logger.LogWarning("Returning cached weather data for {City}", city);
                return lastData;
            }
            throw new Exception($"Failed to fetch weather data for {city} and no cached data available");
        }
 
        private string SafeParseDateTime(string? dateTimeString, string format)
        {
            if (string.IsNullOrEmpty(dateTimeString))
            {
                return string.Empty;
            }
 
            try
            {
                return DateTime.Parse(dateTimeString).ToString(format);
            }
            catch
            {
                return string.Empty;
            }
        }
 
        private string MapWeatherToIcon(string condition)
        {
            if (condition.ToLower().Contains("sun")) return "fa-sun";
            if (condition.ToLower().Contains("cloud")) return "fa-cloud";
            if (condition.ToLower().Contains("rain")) return "fa-cloud-showers-heavy";
            if (condition.ToLower().Contains("snow")) return "fa-snowflake";
            if (condition.ToLower().Contains("storm")) return "fa-bolt";
            return "fa-cloud";
        }
 
        private string GetUVDescription(double uvIndex)
        {
            if (uvIndex < 3) return "Low";
            if (uvIndex < 6) return "Moderate";
            if (uvIndex < 8) return "High";
            if (uvIndex < 11) return "Very High";
            return "Extreme";
        }
 
        private string GetWindDescription(double windMph)
        {
            if (windMph < 1) return "Calm";
            if (windMph < 4) return "Light breeze";
            if (windMph < 8) return "Gentle breeze";
            if (windMph < 13) return "Moderate breeze";
            if (windMph < 18) return "Fresh breeze";
            if (windMph < 25) return "Strong breeze";
            if (windMph < 32) return "High wind";
            if (windMph < 39) return "Gale";
            if (windMph < 47) return "Strong gale";
            if (windMph < 55) return "Storm";
            return "Hurricane force";
        }
 
        private string GetAirQualityDescription(int epaIndex)
        {
            if (epaIndex == 1) return "Good";
            if (epaIndex == 2) return "Moderate";
            if (epaIndex == 3) return "Unhealthy for sensitive groups";
            if (epaIndex == 4) return "Unhealthy";
            if (epaIndex == 5) return "Very Unhealthy";
            if (epaIndex == 6) return "Hazardous";
            return "Unknown";
        }
 
        private static double CalculateDewPoint(double tempF, int humidity)
        {
            try
            {
                double tempC = (tempF - 32) * 5 / 9;
                double dewPointC = tempC - ((100 - humidity) / 5.0);
                return Math.Round(dewPointC * 9 / 5 + 32, 2);
            }
            catch
            {
                return tempF;
            }
        }
 
        private static DateTime TryParseDateTime(string? input, DateTime defaultValue)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return defaultValue;
            }
 
            if (DateTime.TryParse(input, out var result))
            {
                return result;
            }
 
            return defaultValue;
        }
    }
}
