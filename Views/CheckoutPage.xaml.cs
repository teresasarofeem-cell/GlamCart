
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using FINAL_PROJECT_GLAM.Helpers;
using Microsoft.Extensions.DependencyInjection;
using System.Text.RegularExpressions;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class CheckoutPage : ContentPage
    {
        private readonly DatabaseService databaseService;

        private List<CartDisplayItem> cartItems = new();

        public CheckoutPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadCheckoutAsync();
        }

        private async Task LoadCheckoutAsync()
        {
            if (SessionHelper.CurrentUser == null)
            {
                await DisplayAlert(
                    "Login Required",
                    "Please log in before checking out.",
                    "OK");

                PlaceOrderButton.IsEnabled = false;
                return;
            }

            try
            {
                FullNameEntry.Text =
                    SessionHelper.CurrentUser.FullName;

                cartItems = await databaseService.GetCartItemsAsync(
                    SessionHelper.CurrentUser.UserID);

                int itemCount = cartItems.Sum(item => item.Quantity);

                double total = cartItems.Sum(item => item.Subtotal);

                ItemCountLabel.Text = $"Items: {itemCount}";

                TotalLabel.Text = $"${total:F2}";

                PlaceOrderButton.IsEnabled = cartItems.Count > 0;
            }
            catch (Exception ex)
            {
                PlaceOrderButton.IsEnabled = false;

                await DisplayAlert(
                    "Checkout Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnPlaceOrderClicked(
            object sender, EventArgs e)
        {
            if (SessionHelper.CurrentUser == null)
            {
                await DisplayAlert(
                    "Login Required",
                    "Please log in to place an order.",
                    "OK");
                return;
            }

            string fullName = FullNameEntry.Text?.Trim() ?? "";
            string address = AddressEntry.Text?.Trim() ?? "";
            string city = CityEntry.Text?.Trim() ?? "";
            string state = StateEntry.Text?.Trim() ?? "";
            string zip = ZipEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(city) ||
                string.IsNullOrWhiteSpace(state) ||
                string.IsNullOrWhiteSpace(zip))
            {
                await DisplayAlert(
                    "Missing Information",
                    "Please complete all shipping fields.",
                    "OK");
                return;
            }

            if (!Regex.IsMatch(zip, @"^\d{5}$"))
            {
                await DisplayAlert(
                    "Invalid ZIP Code",
                    "Please enter a valid 5-digit ZIP code.",
                    "OK");
                return;
            }

            if (cartItems.Count == 0)
            {
                await DisplayAlert(
                    "Empty Cart",
                    "Please add products before checking out.",
                    "OK");
                return;
            }

            bool confirm = await DisplayAlert(
                "Confirm Order",
                $"Place your order for {TotalLabel.Text}?",
                "Place Order",
                "Cancel");

            if (!confirm)
                return;

            PlaceOrderButton.IsEnabled = false;

            try
            {
                string shippingAddress =
                    $"{address}, {city}, {state} {zip}";

                int orderId = await databaseService.PlaceOrderAsync(
                    SessionHelper.CurrentUser.UserID,
                    fullName,
                    shippingAddress);

                await DisplayAlert(
                    "Order Placed!",
                    $"Thank you for shopping with GlamCart!\n\n" +
                    $"Your order number is #{orderId}.",
                    "OK");

                await Shell.Current.GoToAsync(
                    nameof(OrderConfirmationPage),
                    new Dictionary<string, object>
                    {
                        { "OrderID", orderId }
                    });
            }
            catch (Exception ex)
            {
                PlaceOrderButton.IsEnabled = true;

                await DisplayAlert(
                    "Order Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnBackToCartClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
