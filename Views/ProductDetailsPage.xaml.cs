
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using FINAL_PROJECT_GLAM.Helpers;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class ProductDetailsPage : ContentPage, IQueryAttributable
    {
        private readonly DatabaseService databaseService;
        private Product? currentProduct;

        public ProductDetailsPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        public void ApplyQueryAttributes(
            IDictionary<string, object> query)
        {
            if (query.TryGetValue("Product", out var value) &&
                value is Product product)
            {
                currentProduct = product;
                ShowProduct();
            }
        }

        private void ShowProduct()
        {
            if (currentProduct == null)
                return;

            ProductNameLabel.Text = currentProduct.Name;

            ProductPriceLabel.Text =
                "$" + currentProduct.Price.ToString("F2");

            ProductDescriptionLabel.Text =
                currentProduct.Description;

            ProductImage.Source = currentProduct.Image;

            StockLabel.Text =
                currentProduct.Stock + " available";

            ShadePicker.Items.Clear();

            string[] shades = currentProduct.Shades.Split(
                ',',
                StringSplitOptions.RemoveEmptyEntries |
                StringSplitOptions.TrimEntries);

            foreach (string shade in shades)
                ShadePicker.Items.Add(shade);

            bool hasShades = shades.Length > 0;

            ShadePicker.IsVisible = hasShades;
            ShadeTitleLabel.IsVisible = hasShades;

            if (hasShades)
                ShadePicker.SelectedIndex = 0;

            int maxQuantity =
                Math.Min(10, currentProduct.Stock);

            QuantityStepper.Maximum =
                Math.Max(1, maxQuantity);

            QuantityStepper.Value = 1;

            AddToCartButton.IsEnabled =
                currentProduct.Stock > 0;
        }

        private void OnQuantityChanged(
            object sender, ValueChangedEventArgs e)
        {
            QuantityLabel.Text =
                ((int)e.NewValue).ToString();
        }

        private async void OnAddToCartClicked(
            object sender, EventArgs e)
        {
            if (currentProduct == null)
                return;

            if (SessionHelper.CurrentUser == null)
            {
                await DisplayAlert(
                    "Login Required",
                    "Please log in to add items to your cart.",
                    "OK");
                return;
            }

            string shade =
                ShadePicker.IsVisible
                ? ShadePicker.SelectedItem?.ToString() ?? ""
                : "";

            int quantity =
                (int)QuantityStepper.Value;

            try
            {
                await databaseService.AddToCartAsync(
                    SessionHelper.CurrentUser.UserID,
                    currentProduct.ProductID,
                    shade,
                    quantity);

                await DisplayAlert(
                    "Added to Cart!",
                    currentProduct.Name +
                    " has been added to your cart.",
                    "OK");
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Cart Error",
                    ex.Message,
                    "OK");
            }
        }

        private async void OnBackClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
