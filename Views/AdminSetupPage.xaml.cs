
using FINAL_PROJECT_GLAM.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class AdminSetupPage : ContentPage
    {
        private readonly AdminSetupService adminSetupService;

        public AdminSetupPage()
        {
            InitializeComponent();

            var databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();

            adminSetupService =
                new AdminSetupService(databaseService);
        }

        private async void OnCreateAdminClicked(
            object sender, EventArgs e)
        {
            string fullName = FullNameEntry.Text?.Trim() ?? "";
            string username = UsernameEntry.Text?.Trim() ?? "";
            string email = EmailEntry.Text?.Trim() ?? "";
            string password = PasswordEntry.Text ?? "";
            string confirmPassword =
                ConfirmPasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            {
                await DisplayAlert(
                    "Missing Information",
                    "Please complete all fields.",
                    "OK");
                return;
            }

            if (!System.Net.Mail.MailAddress.TryCreate(
                    email, out var address) ||
                address.Address != email)
            {
                await DisplayAlert(
                    "Invalid Email",
                    "Please enter a valid email address.",
                    "OK");
                return;
            }

            if (password.Length < 8)
            {
                await DisplayAlert(
                    "Invalid Password",
                    "Password must be at least 8 characters.",
                    "OK");
                return;
            }

            if (password != confirmPassword)
            {
                await DisplayAlert(
                    "Passwords Do Not Match",
                    "Please make sure both passwords match.",
                    "OK");
                return;
            }

            CreateAdminButton.IsEnabled = false;

            try
            {
                bool created =
                    await adminSetupService.CreateFirstAdminAsync(
                        username,
                        password,
                        fullName,
                        email);

                if (created)
                {
                    await DisplayAlert(
                        "Success!",
                        "Your administrator account was created. You can now log in.",
                        "OK");

                    await Shell.Current.GoToAsync("..");
                }
                else
                {
                    await DisplayAlert(
                        "Setup Unavailable",
                        "An administrator account already exists.",
                        "OK");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Setup Error",
                    ex.Message,
                    "OK");
            }
            finally
            {
                CreateAdminButton.IsEnabled = true;
            }
        }

        private async void OnBackToLoginClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
