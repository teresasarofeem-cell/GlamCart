
using FINAL_PROJECT_GLAM.Services;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class BeautyAdvisorPage : ContentPage
    {
        private readonly WeatherService weatherService;
        private bool hasLoadedWeather = false;

        public BeautyAdvisorPage()
        {
            InitializeComponent();

            weatherService = new WeatherService();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!hasLoadedWeather)
            {
                hasLoadedWeather = true;
                await LoadWeatherAsync();
            }
        }

        private async Task LoadWeatherAsync()
        {
            RefreshWeatherButton.IsEnabled = false;

            WeatherDescriptionLabel.Text = "Loading weather...";
            BeautyTipLabel.Text = "Finding your beauty tip...";

            try
            {
                WeatherResult weather =
                    await weatherService.GetWeatherAsync();

                TemperatureLabel.Text =
                    $"{weather.Temperature:F0}°F";

                WeatherDescriptionLabel.Text =
                    weather.Description;

                HumidityLabel.Text =
                    $"Humidity: {weather.Humidity}%";

                BeautyTipLabel.Text =
                    GetBeautyTip(weather);
            }
            catch (Exception ex)
            {
                WeatherDescriptionLabel.Text =
                    "Weather unavailable";

                TemperatureLabel.Text = "--°F";
                HumidityLabel.Text = "Humidity: --%";

                BeautyTipLabel.Text =
                    "We couldn't load today's beauty forecast. " +
                    "Please check your internet connection and try again.";

                System.Diagnostics.Debug.WriteLine(
                    "Weather API error: " + ex.Message);
            }
            finally
            {
                RefreshWeatherButton.IsEnabled = true;
            }
        }

        private static string GetBeautyTip(
            WeatherResult weather)
        {
            string description =
                weather.Description.ToLowerInvariant();

            if (description.Contains("sun") ||
                description.Contains("clear"))
            {
                return "It's a bright day! Apply broad-spectrum " +
                       "SPF 30+ before your makeup to help protect " +
                       "your skin from UV rays.";
            }

            if (weather.Humidity >= 70)
            {
                return "It's humid outside! Try a lightweight " +
                       "moisturizer and a setting powder to help " +
                       "your makeup stay comfortable.";
            }

            if (weather.Temperature <= 40)
            {
                return "It's chilly outside! Apply a hydrating " +
                       "moisturizer before foundation to help " +
                       "prevent dry-looking makeup.";
            }

            if (weather.Temperature >= 85)
            {
                return "It's hot outside! Try lightweight makeup " +
                       "and a setting spray for a fresh finish.";
            }

            if (description.Contains("rain") ||
                description.Contains("drizzle"))
            {
                return "Rainy day! Waterproof mascara and a " +
                       "long-lasting setting spray may help " +
                       "your makeup hold up.";
            }

            if (description.Contains("snow"))
            {
                return "Snowy weather calls for extra hydration! " +
                       "Try a moisturizing lip balm and a " +
                       "hydrating foundation.";
            }

            return "Today's a great day for your favorite " +
                   "makeup look! Start with moisturizer, " +
                   "apply SPF, and finish with your " +
                   "favorite GlamCart products.";
        }

        private async void OnRefreshWeatherClicked(
            object sender, EventArgs e)
        {
            await LoadWeatherAsync();
        }
    }
}
