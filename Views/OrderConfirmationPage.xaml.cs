
using FINAL_PROJECT_GLAM.Services;
using FINAL_PROJECT_GLAM.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class OrderConfirmationPage : ContentPage, IQueryAttributable
    {
        private readonly DatabaseService databaseService;

        private int orderId;

        public OrderConfirmationPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        public void ApplyQueryAttributes(
            IDictionary<string, object> query)
        {
            if (query.TryGetValue("OrderID", out var value))
            {
                if (value is int id)
                {
                    orderId = id;
                }
                else if (int.TryParse(
                    value?.ToString(), out int parsedId))
                {
                    orderId = parsedId;
                }
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadOrderAsync();
        }

        private async Task LoadOrderAsync()
        {
            if (SessionHelper.CurrentUser == null)
            {
                await DisplayAlert(
                    "Login Required",
                    "Please log in to view your order.",
                    "OK");

                return;
            }

            if (orderId <= 0)
            {
                await DisplayAlert(
                    "Order Error",
                    "No valid order number was provided.",
                    "OK");

                return;
            }

            try
            {
                var order = await databaseService.GetOrderByIdAsync(
                    SessionHelper.CurrentUser.UserID,
                    orderId);

                if (order == null)
                {
                    await DisplayAlert(
                        "Order Not Found",
                        "We could not find this order.",
                        "OK");

                    return;
                }

                OrderNumberLabel.Text =
                    $"Order #: {order.OrderID}";

                OrderDateLabel.Text =
                    $"Date: {order.OrderDate:MMMM dd, yyyy}";

                OrderStatusLabel.Text =
                    $"Status: {order.Status}";

                CustomerNameLabel.Text =
                    order.FullName;

                ShippingAddressLabel.Text =
                    order.ShippingAddress;

                OrderTotalLabel.Text =
                    $"${order.TotalAmount:F2}";
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Order Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnContinueShoppingClicked(
            object sender, EventArgs e)
        {
            try
            {
                // Return to the existing shopping homepage.
                // This removes the checkout and confirmation
                // pages from the navigation stack.
                await Shell.Current.GoToAsync("../../..");
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Navigation Error",
                    ex.Message,
                    "OK");
            }
        }
    }
}
