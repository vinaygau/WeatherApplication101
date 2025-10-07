// WeatherApiResponse.cs (or similar file in your Models folder)
using Newtonsoft.Json;
using System.Collections.Generic;

namespace WeatherApplication.Models
{
    // This is the top-level response from the WeatherAPI
    public class WeatherApiResponse
    {
        [JsonProperty("location")]
        public LocationData? Location { get; set; }
 

        [JsonProperty("current")]
        public CurrentData? Current { get; set; }
 
        [JsonProperty("forecast")]
        public ForecastData? Forecast { get; set; }
 
        [JsonProperty("error")]
        public WeatherApiError? Error { get; set; }
    }
 
    public class WeatherApiError
    {
        [JsonProperty("code")]
        public int Code { get; set; }
        [JsonProperty("message")]
        public string? Message { get; set; }
    }
 
    public class LocationData
    {
        [JsonProperty("name")]
        public string? Name { get; set; }
        [JsonProperty("region")]
        public string? Region { get; set; }
        [JsonProperty("country")]
        public string? Country { get; set; }
        [JsonProperty("lat")]
        public double Lat { get; set; }
        [JsonProperty("lon")]
        public double Lon { get; set; }
        [JsonProperty("tz_id")]
        public string? TzId { get; set; }
        [JsonProperty("localtime_epoch")]
        public long LocaltimeEpoch { get; set; }
        [JsonProperty("localtime")]
        public string? Localtime { get; set; }
    }
 
    public class CurrentData
    {
        [JsonProperty("last_updated_epoch")]
        public long LastUpdatedEpoch { get; set; }
        [JsonProperty("last_updated")]
        public string? LastUpdated { get; set; }
        [JsonProperty("temp_c")]
        public double TempC { get; set; }
        [JsonProperty("temp_f")]
        public double TempF { get; set; }
        [JsonProperty("is_day")]
        public int IsDay { get; set; }
        [JsonProperty("condition")]
        public ConditionData? Condition { get; set; }
        [JsonProperty("wind_mph")]
        public double WindMph { get; set; }
        [JsonProperty("wind_kph")]
        public double WindKph { get; set; }
        [JsonProperty("wind_degree")]
        public int WindDegree { get; set; }
        [JsonProperty("wind_dir")]
        public string? WindDir { get; set; }
        [JsonProperty("pressure_mb")]
        public double PressureMb { get; set; }
        [JsonProperty("pressure_in")]
        public double PressureIn { get; set; }
        [JsonProperty("precip_mm")]
        public double PrecipMm { get; set; }
        [JsonProperty("precip_in")]
        public double PrecipIn { get; set; }
        [JsonProperty("humidity")]
        public int Humidity { get; set; }
        [JsonProperty("cloud")]
        public int Cloud { get; set; }
        [JsonProperty("feelslike_c")]
        public double FeelslikeC { get; set; }
        [JsonProperty("feelslike_f")]
        public double FeelslikeF { get; set; }
        [JsonProperty("vis_km")]
        public double VisKm { get; set; }
        [JsonProperty("vis_miles")]
        public double VisMiles { get; set; }
        [JsonProperty("uv")]
        public double Uv { get; set; }
        [JsonProperty("gust_mph")]
        public double GustMph { get; set; }
        [JsonProperty("gust_kph")]
        public double GustKph { get; set; }
        [JsonProperty("air_quality")]
        public AirQualityData? AirQuality { get; set; }
    }
 
    public class ConditionData
    {
        [JsonProperty("text")]
        public string? Text { get; set; }
        [JsonProperty("icon")]
        public string? Icon { get; set; }
        [JsonProperty("code")]
        public int Code { get; set; }
    }
 
    public class AirQualityData
    {
        [JsonProperty("us-epa-index")]
        public int UsEpaIndex { get; set; }
        // Add other AQI parameters if needed, e.g., co, no2, o3, so2, pm2_5, pm10
    }
 
    public class ForecastData
    {
        [JsonProperty("forecastday")]
        public List<ForecastDayData>? ForecastDay { get; set; }
    }
 
    public class ForecastDayData
    {
        [JsonProperty("date")]
        public string? Date { get; set; }
        [JsonProperty("date_epoch")]
        public long DateEpoch { get; set; }
        [JsonProperty("day")]
        public DayData? Day { get; set; }
        [JsonProperty("astro")]
        public AstroData? Astro { get; set; }
        [JsonProperty("hour")]
        public List<HourData>? Hour { get; set; }
    }
 
    public class DayData
    {
        [JsonProperty("maxtemp_c")]
        public double MaxTempC { get; set; }
        [JsonProperty("maxtemp_f")]
        public double MaxTempF { get; set; }
        [JsonProperty("mintemp_c")]
        public double MinTempC { get; set; }
        [JsonProperty("mintemp_f")]
        public double MinTempF { get; set; }
        [JsonProperty("avgtemp_c")]
        public double AvgTempC { get; set; }
        [JsonProperty("avgtemp_f")]
        public double AvgTempF { get; set; }
        [JsonProperty("maxwind_mph")]
        public double MaxWindMph { get; set; }
        [JsonProperty("maxwind_kph")]
        public double MaxWindKph { get; set; }
        [JsonProperty("totalprecip_mm")]
        public double TotalPrecipMm { get; set; }
        [JsonProperty("totalprecip_in")]
        public double TotalPrecipIn { get; set; }
        [JsonProperty("totalsnow_cm")]
        public double TotalSnowCm { get; set; }
        [JsonProperty("avgvis_km")]
        public double AvgVisKm { get; set; }
        [JsonProperty("avgvis_miles")]
        public double AvgVisMiles { get; set; }
        [JsonProperty("avghumidity")]
        public int AvgHumidity { get; set; }
        [JsonProperty("daily_will_it_rain")]
        public int DailyWillItRain { get; set; }
        [JsonProperty("daily_chance_of_rain")]
        public int DailyChanceOfRain { get; set; }
        [JsonProperty("daily_will_it_snow")]
        public int DailyWillItSnow { get; set; }
        [JsonProperty("daily_chance_of_snow")]
        public int DailyChanceOfSnow { get; set; }
        [JsonProperty("condition")]
        public ConditionData? Condition { get; set; }
        [JsonProperty("uv")]
        public double Uv { get; set; }
    }
 
    public class AstroData
    {
        [JsonProperty("sunrise")]
        public string? Sunrise { get; set; }
        [JsonProperty("sunset")]
        public string? Sunset { get; set; }
        [JsonProperty("moonrise")]
        public string? Moonrise { get; set; }
        [JsonProperty("moonset")]
        public string? Moonset { get; set; }
        [JsonProperty("moon_phase")]
        public string? MoonPhase { get; set; }
        [JsonProperty("moon_illumination")]
        public string? MoonIllumination { get; set; }
    }
 
    public class HourData
    {
        [JsonProperty("time_epoch")]
        public long TimeEpoch { get; set; }
        [JsonProperty("time")]
        public string? Time { get; set; }
        [JsonProperty("temp_c")]
        public double TempC { get; set; }
        [JsonProperty("temp_f")]
        public double TempF { get; set; }
        [JsonProperty("is_day")]
        public int IsDay { get; set; }
        [JsonProperty("condition")]
        public ConditionData? Condition { get; set; }
        [JsonProperty("wind_mph")]
        public double WindMph { get; set; }
        [JsonProperty("wind_kph")]
        public double WindKph { get; set; }
        [JsonProperty("wind_degree")]
        public int WindDegree { get; set; }
        [JsonProperty("wind_dir")]
        public string? WindDir { get; set; }
        [JsonProperty("pressure_mb")]
        public double PressureMb { get; set; }
        [JsonProperty("pressure_in")]
        public double PressureIn { get; set; }
        [JsonProperty("precip_mm")]
        public double PrecipMm { get; set; }
        [JsonProperty("precip_in")]
        public double PrecipIn { get; set; }
        [JsonProperty("humidity")]
        public int Humidity { get; set; }
        [JsonProperty("cloud")]
        public int Cloud { get; set; }
        [JsonProperty("feelslike_c")]
        public double FeelslikeC { get; set; }
        [JsonProperty("feelslike_f")]
        public double FeelslikeF { get; set; }
        [JsonProperty("windchill_c")]
        public double WindchillC { get; set; }
        [JsonProperty("windchill_f")]
        public double WindchillF { get; set; }
        [JsonProperty("heatindex_c")]
        public double HeatindexC { get; set; }
        [JsonProperty("heatindex_f")]
        public double HeatindexF { get; set; }
        [JsonProperty("dewpoint_c")]
        public double DewpointC { get; set; }
        [JsonProperty("dewpoint_f")]
        public double DewpointF { get; set; }
        [JsonProperty("will_it_rain")]
        public int WillItRain { get; set; }
        [JsonProperty("chance_of_rain")]
        public int ChanceOfRain { get; set; }
        [JsonProperty("will_it_snow")]
        public int WillItSnow { get; set; }
        [JsonProperty("chance_of_snow")]
        public int ChanceOfSnow { get; set; }
        [JsonProperty("vis_km")]
        public double VisKm { get; set; }
        [JsonProperty("vis_miles")]
        public double VisMiles { get; set; }
        [JsonProperty("gust_mph")]
        public double GustMph { get; set; }
        [JsonProperty("gust_kph")]
        public double GustKph { get; set; }
        [JsonProperty("uv")]
        public double Uv { get; set; }
    }
}
