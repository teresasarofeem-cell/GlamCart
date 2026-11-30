
using System.Globalization;
using FINAL_PROJECT_GLAM.Helpers;
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class ProductEditorPage : ContentPage, IQueryAttributable
    {
        private readonly DatabaseService databaseService;
        private int productId;
        private Product? currentProduct;

        public ProductEditorPage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();
        }

        public void ApplyQueryAttributes(
            IDictionary<string, object> query)
        {
            if (query.TryGetValue("ProductID", out object? value) &&
                int.TryParse(value?.ToString(), out int id))
            {
                productId = id;
            }
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();

            if (!SessionHelper.IsAdmin)
            {
                await DisplayAlert(
                    "Access Denied",
                    "Only administrators can edit products.",
                    "OK");

                await Shell.Current.GoToAsync("..");
                return;
            }

            if (productId > 0)
            {
                await LoadProductAsync();
            }
            else
            {
                PageTitleLabel.Text = "Add New Product";
                Title = "Add Product";
            }
        }

        private async Task LoadProductAsync()
        {
            try
            {
                currentProduct =
                    await databaseService.GetProductByIdAsync(productId);

                if (currentProduct == null)
                {
                    await DisplayAlert(
                        "Not Found",
                        "This product could not be found.",
                        "OK");

                    await Shell.Current.GoToAsync("..");
                    return;
                }

                PageTitleLabel.Text = "Edit Product";
                Title = "Edit Product";

                NameEntry.Text = currentProduct.Name;
                CategoryPicker.SelectedItem = currentProduct.Category;
                PriceEntry.Text =
                    currentProduct.Price.ToString(
                        "F2", CultureInfo.InvariantCulture);
                StockEntry.Text =
                    currentProduct.Stock.ToString();
                DescriptionEditor.Text =
                    currentProduct.Description;
                ShadesEntry.Text =
                    currentProduct.Shades;
                ImageEntry.Text =
                    currentProduct.Image;
                FeaturedCheckBox.IsChecked =
                    currentProduct.IsFeatured;
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Could not load product: " + ex.Message,
                    "OK");
            }
        }

        private async void OnSaveProductClicked(
            object sender, EventArgs e)
        {
            if (!SessionHelper.IsAdmin)
                return;

            string name = NameEntry.Text?.Trim() ?? "";
            string category =
                CategoryPicker.SelectedItem?.ToString() ?? "";
            string priceText = PriceEntry.Text?.Trim() ?? "";
            string stockText = StockEntry.Text?.Trim() ?? "";
            string description =
                DescriptionEditor.Text?.Trim() ?? "";
            string shades = ShadesEntry.Text?.Trim() ?? "";
            string image = ImageEntry.Text?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(category) ||
                string.IsNullOrWhiteSpace(description))
            {
                await DisplayAlert(
                    "Missing Information",
                    "Please enter a name, category, and description.",
                    "OK");
                return;
            }

            if (!double.TryParse(
                    priceText,
                    NumberStyles.Number,
                    CultureInfo.InvariantCulture,
                    out double price) ||
                !double.IsFinite(price) ||
                price <= 0)
            {
                await DisplayAlert(
                    "Invalid Price",
                    "Please enter a valid price greater than zero.",
                    "OK");
                return;
            }

            if (!int.TryParse(stockText, out int stock) ||
                stock < 0)
            {
                await DisplayAlert(
                    "Invalid Stock",
                    "Stock must be a whole number of zero or more.",
                    "OK");
                return;
            }

            // Clean up the comma-separated shade list.
            string cleanedShades = string.Join(
                ",",
                shades.Split(
                    ',',
                    StringSplitOptions.RemoveEmptyEntries |
                    StringSplitOptions.TrimEntries));

            SaveProductButton.IsEnabled = false;

            try
            {
                // Preserve the existing product ID when editing.
                Product product = currentProduct ?? new Product();

                product.Name = name;
                product.Brand = "e.l.f.";
                product.Category = category;
                product.Price = price;
                product.Stock = stock;
                product.Description = description;
                product.Shades = cleanedShades;
                product.Image = image;
                product.IsFeatured = FeaturedCheckBox.IsChecked;

                await databaseService.SaveProductAsync(product);

                await DisplayAlert(
                    "Success!",
                    currentProduct == null
                        ? "Product added successfully!"
                        : "Product updated successfully!",
                    "OK");

                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Save Error",
                    ex.Message,
                    "OK");
            }
            finally
            {
                SaveProductButton.IsEnabled = true;
            }
        }

        private async void OnCancelClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync("..");
        }
    }
}
