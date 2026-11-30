
using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace FINAL_PROJECT_GLAM.Services
{
    public class WeatherService
    {
        private static readonly HttpClient httpClient = new()
        {
            Timeout = TimeSpan.FromSeconds(15)
        };

        public async Task<WeatherResult> GetWeatherAsync()
        {
            // Fixed demo location: Northwest Indiana
            const double latitude = 41.56;
            const double longitude = -87.50;

            string url =
                "https://api.open-meteo.com/v1/forecast" +
                $"?latitude={latitude}" +
                $"&longitude={longitude}" +
                "&current=temperature_2m,relative_humidity_2m,weather_code" +
                "&temperature_unit=fahrenheit" +
                "&timezone=America%2FChicago";

            var response =
                await httpClient.GetFromJsonAsync<WeatherResponse>(url);

            if (response?.Current == null)
            {
                throw new Exception(
                    "Weather information is unavailable.");
            }

            return new WeatherResult
            {
                Temperature = response.Current.Temperature,
                Humidity = response.Current.Humidity,
                Description = GetWeatherDescription(
                    response.Current.WeatherCode)
            };
        }

        private static string GetWeatherDescription(int code)
        {
            return code switch
            {
                0 => "Clear sky",
                1 or 2 => "Mostly clear",
                3 => "Cloudy",
                45 or 48 => "Foggy",
                51 or 53 or 55 => "Drizzle",
                61 or 63 or 65 => "Rainy",
                71 or 73 or 75 => "Snowy",
                80 or 81 or 82 => "Rain showers",
                95 or 96 or 99 => "Thunderstorms",
                _ => "Changing weather"
            };
        }
    }

    public class WeatherResult
    {
        public double Temperature { get; set; }
        public int Humidity { get; set; }
        public string Description { get; set; } = "";
    }

    public class WeatherResponse
    {
        [JsonPropertyName("current")]
        public CurrentWeather? Current { get; set; }
    }

    public class CurrentWeather
    {
        [JsonPropertyName("temperature_2m")]
        public double Temperature { get; set; }

        [JsonPropertyName("relative_humidity_2m")]
        public int Humidity { get; set; }

        [JsonPropertyName("weather_code")]
        public int WeatherCode { get; set; }
    }
}
