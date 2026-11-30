
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using FINAL_PROJECT_GLAM.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class CartPage : ContentPage
    {
        private readonly DatabaseService databaseService;

        private List<CartDisplayItem> cartItems = new();

        public CartPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            await LoadCartAsync();
        }

        private async Task LoadCartAsync()
        {
            if (SessionHelper.CurrentUser == null)
            {
                cartItems = new List<CartDisplayItem>();

                CartCollection.ItemsSource = cartItems;

                TotalLabel.Text = "$0.00";

                CheckoutButton.IsEnabled = false;

                return;
            }

            try
            {
                cartItems = await databaseService.GetCartItemsAsync(
                    SessionHelper.CurrentUser.UserID);

                CartCollection.ItemsSource = cartItems;

                double total = cartItems.Sum(item => item.Subtotal);

                TotalLabel.Text = $"${total:F2}";

                CheckoutButton.IsEnabled = cartItems.Count > 0;
            }
            catch (Exception ex)
            {
                CheckoutButton.IsEnabled = false;

                await DisplayAlert(
                    "Cart Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnRemoveClicked(
            object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is int cartItemId)
            {
                bool confirm = await DisplayAlert(
                    "Remove Product",
                    "Remove this item from your cart?",
                    "Remove",
                    "Cancel");

                if (!confirm)
                    return;

                if (SessionHelper.CurrentUser == null)
                    return;

                try
                {
                    await databaseService.RemoveCartItemAsync(
                        SessionHelper.CurrentUser.UserID,
                        cartItemId);

                    await LoadCartAsync();
                }
                catch (Exception ex)
                {
                    await DisplayAlert(
                        "Remove Error",
                        ex.Message,
                        "OK");
                }
            }
        }

        private async void OnCheckoutClicked(
            object sender, EventArgs e)
        {
            if (SessionHelper.CurrentUser == null)
            {
                await DisplayAlert(
                    "Login Required",
                    "Please log in before checking out.",
                    "OK");

                return;
            }

            if (cartItems.Count == 0)
            {
                await DisplayAlert(
                    "Empty Cart",
                    "Please add makeup products before checking out.",
                    "OK");

                return;
            }

            await Shell.Current.GoToAsync(
                nameof(CheckoutPage));
        }

        private async void OnContinueShoppingClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
