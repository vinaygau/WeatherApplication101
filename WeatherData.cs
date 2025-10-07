using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
 
namespace WeatherApplication.Models
{
    public class WeatherData
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string? Id { get; set; }
 
        [BsonElement("city")]
        public string City { get; set; } = string.Empty;
 

        [BsonElement("country")]
        public string Country { get; set; } = string.Empty;
 
        [BsonElement("temperature")]
        public double Temperature { get; set; }
 
        [BsonElement("feelsLike")]
        public double FeelsLike { get; set; }
 
        [BsonElement("dayMaxTemp")]
        public double DayMaxTemp { get; set; }
 
        [BsonElement("humidity")]
        public int Humidity { get; set; }
 
        [BsonElement("dewPoint")]
        public double DewPoint { get; set; }
 
        [BsonElement("pressure")]
        public int Pressure { get; set; }
 
        [BsonElement("windSpeed")]
        public double WindSpeed { get; set; }
 
        [BsonElement("windDirection")]
        public string WindDirection { get; set; } = string.Empty;
 
        [BsonElement("uvIndex")]
        public double UVIndex { get; set; }
 
        [BsonElement("weatherCondition")]
        public string WeatherCondition { get; set; } = "Clear";
 
        [BsonElement("timeOfDay")]
        public string TimeOfDay { get; set; } = "Day";
 
        [BsonElement("date")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Date { get; set; }
 

        [BsonElement("sunrise")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Sunrise { get; set; }
 
        [BsonElement("sunset")]
        [BsonDateTimeOptions(Kind = DateTimeKind.Utc)]
        public DateTime Sunset { get; set; }
 
        [BsonElement("uvDescription")]
        public string UVDescription { get; set; } = "Low";
 
        [BsonElement("pressureDescription")]
        public string PressureDescription { get; set; } = "Normal";
 
        [BsonElement("windDescription")]
        public string WindDescription { get; set; } = "Calm";
 
        [BsonElement("airPollution")]
        public int AirPollution { get; set; }
 
        [BsonElement("airQualityDescription")]
        public string AirQualityDescription { get; set; } = "Good";
 
        [BsonElement("hourlyForecast")]
        public List<HourlyForecast> HourlyForecast { get; set; } = new
List<HourlyForecast>();
 
        [BsonElement("tomorrowHourlyForecast")]
        public List<HourlyForecast> TomorrowHourlyForecast { get; set; } =
new List<HourlyForecast>();
 
        [BsonElement("weeklyForecast")]
        public List<DailyForecast> WeeklyForecast { get; set; } = new
List<DailyForecast>();
    }
}
