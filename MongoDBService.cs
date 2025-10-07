using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using WeatherApplication.Models;
using Microsoft.Extensions.Logging;
using MongoDB.Bson;
 
namespace WeatherApplication.Services
{
    public class MongoDBService : IMongoDBService
    {
        private readonly IMongoCollection<WeatherData> _weatherCollection;
        private readonly ILogger<MongoDBService> _logger;
 
        public MongoDBService(
            IMongoClient mongoClient,
            ILogger<MongoDBService> logger)
        {
            _logger = logger;
            var database = mongoClient.GetDatabase("WeatherDB");
            _weatherCollection =
database.GetCollection<WeatherData>("WeatherData");
        }
 
        public async Task CreateWeatherDataAsync(WeatherData weatherData)
        {
            try
            {
                if (string.IsNullOrEmpty(weatherData.Id))
                {
                    weatherData.Id = ObjectId.GenerateNewId().ToString();
                }
                
                await _weatherCollection.InsertOneAsync(weatherData);
                _logger.LogInformation("Created weather data for {City}",
weatherData.City);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating weather data for {City}", weatherData.City);
                throw;
            }
        }
 
        public async Task<WeatherData> GetWeatherDataByIdAsync(string id)
        {
            try
            {
                return await _weatherCollection.Find(w => w.Id ==
id).FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving weather data with ID {Id}", id);
                throw;
            }
        }
 
        public async Task<List<WeatherData>>
GetWeatherDataByCityAsync(string city)
        {
            try
            {
                return await _weatherCollection.Find(w => w.City ==
city).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving weather data for city {City}", city);
                throw;
            }
        }
 
        public async Task<WeatherData>
GetLatestWeatherDataByCityAsync(string city)
        {
            try
            {
                var sort = Builders<WeatherData>.Sort.Descending(w =>
w.Date);
                return await _weatherCollection.Find(w => w.City == city)
                    .Sort(sort)
                    .FirstOrDefaultAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving latest weather data for city {City}", city);
                throw;
            }
        }
 
        public async Task<List<WeatherData>> GetAllWeatherDataAsync()
        {
            try
            {
                return await _weatherCollection.Find(_ =>
true).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all weather data");
                throw;
            }
        }
 
        public async Task UpdateWeatherDataAsync(string id, WeatherData
weatherData)
        {
            try
            {
                weatherData.Id = id;
                var result = await _weatherCollection.ReplaceOneAsync(w =>
w.Id == id, weatherData);
                
                if (result.MatchedCount == 0)
                {
                    throw new KeyNotFoundException($"Weather data with ID {id} not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating weather data with ID {Id}", id);
                throw;
            }
        }
 
        public async Task DeleteWeatherDataAsync(string id)
        {
            try
            {
                var result = await _weatherCollection.DeleteOneAsync(w =>
w.Id == id);
                
                if (result.DeletedCount == 0)
                {
                    throw new KeyNotFoundException($"Weather data with ID {id} not found");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting weather data with ID {Id}", id);
                throw;
            }
        }
 
        public async Task DeleteAllWeatherDataForCityAsync(string city)
        {
            try
            {
                var result = await _weatherCollection.DeleteManyAsync(w =>
w.City == city);
                _logger.LogInformation("Deleted {Count} records for city {City}", result.DeletedCount, city);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting weather data for city {City}", city);
                throw;
            }
        }
 
        public async Task<List<WeatherData>>
GetWeatherDataByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            try
            {
                return await _weatherCollection.Find(w =>
                    w.Date >= startDate && w.Date <=
endDate).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving weather data between {StartDate} and {EndDate}",
                    startDate, endDate);
                throw;
            }
        }
 
        public async Task<List<string>> GetAllCitiesAsync()
        {
            try
            {
                return await _weatherCollection
                    .Distinct<string>("City",
FilterDefinition<WeatherData>.Empty)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving all cities");
                throw;
            }
        }
 
        public async Task CreateIndexesAsync()
        {
            try
            {
                var indexModels = new List<CreateIndexModel<WeatherData>>
                {
                    new(Builders<WeatherData>.IndexKeys.Ascending(x =>
x.City)),
                    new(Builders<WeatherData>.IndexKeys.Descending(x =>
x.Date)),
                    new(Builders<WeatherData>.IndexKeys
                        .Ascending(x => x.City)
                        .Descending(x => x.Date))
                };
 
                await
_weatherCollection.Indexes.CreateManyAsync(indexModels);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while initializing the database");
                throw;
            }
        }
    }
}
