
using FINAL_PROJECT_GLAM.Helpers;
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using Microsoft.Extensions.DependencyInjection;
using SQLite;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class ManageOrdersPage : ContentPage
    {
        private readonly DatabaseService databaseService;

        public ManageOrdersPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!SessionHelper.IsAdmin)
            {
                await DisplayAlert(
                    "Access Denied",
                    "Only administrators can manage orders.",
                    "OK");

                await Shell.Current.GoToAsync("..");
                return;
            }

            await LoadOrdersAsync();
        }

        private async Task LoadOrdersAsync()
        {
            try
            {
                await databaseService.InitAsync();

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

                    orders = orders
                        .OrderByDescending(o => o.OrderDate)
                        .ToList();

                    OrdersCollectionView.ItemsSource = orders;

                    TotalOrdersLabel.Text =
                        $"Total Orders: {orders.Count}";

                    double totalRevenue =
                        orders.Sum(o => o.TotalAmount);

                    TotalRevenueLabel.Text =
                        $"Total Revenue: ${totalRevenue:F2}";
                }
                finally
                {
                    await connection.CloseAsync();
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Could not load orders: " + ex.Message,
                    "OK");
            }
        }

        private async void OnUpdateStatusClicked(
            object sender, EventArgs e)
        {
            if (!SessionHelper.IsAdmin)
                return;

            if (sender is not Button button ||
                button.CommandParameter is not Order order)
                return;

            string selectedStatus = await DisplayActionSheet(
                $"Update Order #{order.OrderID}",
                "Cancel",
                null,
                "Placed",
                "Processing",
                "Shipped",
                "Delivered",
                "Cancelled");

            if (string.IsNullOrWhiteSpace(selectedStatus) ||
                selectedStatus == "Cancel")
                return;

            try
            {
                string dbPath = Path.Combine(
                    FileSystem.AppDataDirectory,
                    "glamcart.db3");

                var connection =
                    new SQLiteAsyncConnection(dbPath);

                try
                {
                    // Reload the saved order before updating.
                    var savedOrder = await connection
                        .Table<Order>()
                        .Where(o => o.OrderID == order.OrderID)
                        .FirstOrDefaultAsync();

                    if (savedOrder == null)
                    {
                        await DisplayAlert(
                            "Not Found",
                            "This order no longer exists.",
                            "OK");
                        return;
                    }

                    savedOrder.Status = selectedStatus;

                    await connection.UpdateAsync(savedOrder);
                }
                finally
                {
                    await connection.CloseAsync();
                }

                await DisplayAlert(
                    "Updated!",
                    $"Order #{order.OrderID} is now {selectedStatus}.",
                    "OK");

                await LoadOrdersAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Could not update order: " + ex.Message,
                    "OK");
            }
        }
    }
}
