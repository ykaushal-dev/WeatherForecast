namespace WeatherForecastAPI.Models
{
    public class WeatherRecord
    {
        public int Id { get; set; }
        public string City { get; set; } = string.Empty;
        public double TemperatureC { get; set; }
        public string Condition { get; set; } = string.Empty;
        public DateTime Date { get; set; } = DateTime.Now;

        public double TemperatureF => 32 + (TemperatureC / 0.5556);
    }
}
