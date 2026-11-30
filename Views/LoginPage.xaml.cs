
using FINAL_PROJECT_GLAM.Helpers;
using FINAL_PROJECT_GLAM.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class LoginPage : ContentPage
    {
        private readonly DatabaseService databaseService;

        public LoginPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        private async void OnLoginClicked(
            object sender, EventArgs e)
        {
            string username =
                UsernameEntry.Text?.Trim() ?? "";

            string password =
                PasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert(
                    "Missing Information",
                    "Please enter your username and password.",
                    "OK");

                return;
            }

            try
            {
                var user = await databaseService.LoginUserAsync(
                    username,
                    password);

                if (user == null)
                {
                    await DisplayAlert(
                        "Login Failed",
                        "Incorrect username or password.",
                        "OK");

                    return;
                }

                SessionHelper.CurrentUser = user;

                if (SessionHelper.IsAdmin)
                {
                    await Shell.Current.GoToAsync(
                        nameof(AdminDashboardPage));
                }
                else
                {
                    await Shell.Current.GoToAsync(
                        nameof(HomePage));
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Login Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnRegisterClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(RegisterPage));
        }
    }
}
