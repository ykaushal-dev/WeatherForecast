using System.Text.Json;

namespace WeatherForecastAPI.Services
{
    public class ExternalWeatherService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey = "7253941d2333973058f36fce06b0cce1";

        public ExternalWeatherService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<object?> GetCurrentWeatherAsync(string city)
        {
            var url = $"https://api.openweathermap.org/data/2.5/weather?q={city}&appid={_apiKey}&units=metric";
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode) return null;

            var json = await response.Content.ReadAsStringAsync();
            return JsonSerializer.Deserialize<object>(json);
        }
    }
}
