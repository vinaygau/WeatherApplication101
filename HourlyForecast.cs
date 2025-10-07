namespace WeatherApplication.Models
{
    public class HourlyForecast
    {
        public string Time { get; set; } = string.Empty;
        public double Temperature { get; set; }
        public string Icon { get; set; } = string.Empty;
    }
}
