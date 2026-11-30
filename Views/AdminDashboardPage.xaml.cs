
using FINAL_PROJECT_GLAM.Helpers;
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using Microsoft.Extensions.DependencyInjection;
using SQLite;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class AdminDashboardPage : ContentPage
    {
        private readonly DatabaseService databaseService;

        public AdminDashboardPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadDashboardAsync();
        }

        private async Task LoadDashboardAsync()
        {
            if (!SessionHelper.IsAdmin)
            {
                await DisplayAlert(
                    "Access Denied",
                    "Only administrators can access this page.",
                    "OK");

                await Shell.Current.GoToAsync("..");
                return;
            }

            try
            {
                // Load products from SQLite.
                var products =
                    await databaseService.GetProductsAsync();

                ProductCountLabel.Text =
                    $"Total Products: {products.Count}";

                // Load saved customer orders.
                string dbPath = Path.Combine(
                    FileSystem.AppDataDirectory,
                    "glamcart.db3");

                var connection =
                    new SQLiteAsyncConnection(dbPath);

                try
                {
                    var orders = await connection
                        .Table<Order>()
                        .ToListAsync();

                    OrderCountLabel.Text =
                        $"Total Orders: {orders.Count}";

                    double totalSales =
                        orders.Sum(o => o.TotalAmount);

                    RevenueLabel.Text =
                        $"Total Sales: ${totalSales:F2}";
                }
                finally
                {
                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Dashboard Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnManageProductsClicked(
            object sender, EventArgs e)
        {
            if (!SessionHelper.IsAdmin)
                return;

            await Shell.Current.GoToAsync(
                nameof(ManageProductsPage));
        }

        private async void OnManageOrdersClicked(
            object sender, EventArgs e)
        {
            if (!SessionHelper.IsAdmin)
                return;

            await Shell.Current.GoToAsync(
                nameof(ManageOrdersPage));
        }

        private async void OnLogoutClicked(
            object sender, EventArgs e)
        {
            bool confirm = await DisplayAlert(
                "Log Out",
                "Are you sure you want to log out?",
                "Log Out",
                "Cancel");

            if (!confirm)
                return;

            SessionHelper.Logout();

            Application.Current!.Windows[0].Page =
                new AppShell();
        }
    }
}
