namespace WeatherApplication.Models
{
    public class DailyForecast
    {
        public string? Day { get; set; }
        public double HighTemp { get; set; }
        public double LowTemp { get; set; }
        public string? Condition { get; set; }
        public string? Icon { get; set; }
    }
}
