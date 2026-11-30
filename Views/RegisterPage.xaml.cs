
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using FINAL_PROJECT_GLAM.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class RegisterPage : ContentPage
    {
        private readonly DatabaseService databaseService;

        public RegisterPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        private async void OnRegisterClicked(
            object sender, EventArgs e)
        {
            string fullName =
                FullNameEntry.Text?.Trim() ?? "";

            string username =
                UsernameEntry.Text?.Trim() ?? "";

            string email =
                EmailEntry.Text?.Trim() ?? "";

            string password =
                PasswordEntry.Text ?? "";

            string confirmPassword =
                ConfirmPasswordEntry.Text ?? "";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(confirmPassword))
            {
                await DisplayAlert(
                    "Missing Information",
                    "Please fill in all fields.",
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
                    "Password Error",
                    "Passwords do not match.",
                    "OK");
                return;
            }

            var user = new User
            {
                FullName = fullName,
                Username = username,
                Email = email,
                PasswordHash = PasswordHelper.HashPassword(password),
                Role = "Customer"
            };

            try
            {
                bool success =
                    await databaseService.RegisterUserAsync(user);

                if (!success)
                {
                    await DisplayAlert(
                        "Username Taken",
                        "Please choose another username.",
                        "OK");
                    return;
                }

                await DisplayAlert(
                    "Success!",
                    "Your GlamCart account has been created! Please log in.",
                    "OK");

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception)
            {
                await DisplayAlert(
                    "Error",
                    "Unable to create your account. Please try again.",
                    "OK");
            }
        }

        private async void OnLoginClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
