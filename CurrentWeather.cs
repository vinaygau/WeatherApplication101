namespace WeatherApplication.Models
{
    public class CurrentWeather
    {
        public string WeatherCondition { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public double MinTemp { get; set; }
        public double MaxTemp { get; set; }
        public int AQI { get; set; }
        public DateTime Time { get; set; }
        public string? MoonPhase { get; set; }
        public double FeelsLike { get; set; }
        public int Humidity { get; set; }
        public double DewPoint { get; set; }
        public int Pressure { get; set; }
        public string PressureDescription { get; set; } = string.Empty;
        public double WindSpeed { get; set; }
        public string WindDirection { get; set; } = string.Empty;
        public string WindDescription { get; set; } = string.Empty;
        public double UVIndex { get; set; }
        public string UVDescription { get; set; } = string.Empty;
        public DateTime Sunrise { get; set; }
        public DateTime Sunset { get; set; }
    }
}
