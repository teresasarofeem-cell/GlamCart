
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class HomePage : ContentPage
    {
        private readonly DatabaseService databaseService;
        private List<Product> allProducts = new();

        public HomePage()
        {
            InitializeComponent();

            databaseService = IPlatformApplication.Current!
                .Services.GetRequiredService<DatabaseService>();

            CategoryPicker.SelectedIndex = 0;
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                allProducts = await databaseService.GetProductsAsync();
                FilterProducts();
            }
            catch (Exception)
            {
                await DisplayAlert(
                    "Error",
                    "Unable to load makeup products.",
                    "OK");
            }
        }

        private void FilterProducts()
        {
            string search = ProductSearchBar.Text?.Trim() ?? "";

            string category =
                CategoryPicker.SelectedItem?.ToString()
                ?? "All Products";

            var filtered = allProducts.Where(p =>
                (string.IsNullOrEmpty(search) ||
                 p.Name.Contains(
                     search, StringComparison.OrdinalIgnoreCase)) &&
                (category == "All Products" ||
                 p.Category == category))
                .ToList();

            ProductsCollection.ItemsSource = filtered;
        }

        private void OnSearchTextChanged(
            object sender, TextChangedEventArgs e)
        {
            FilterProducts();
        }

        private void OnCategoryChanged(
            object sender, EventArgs e)
        {
            if (ProductsCollection != null)
                FilterProducts();
        }

        private async void OnViewProductClicked(
            object sender, EventArgs e)
        {
            if (sender is Button button &&
                button.CommandParameter is Product product)
            {
                await Shell.Current.GoToAsync(
                    nameof(ProductDetailsPage),
                    new Dictionary<string, object>
                    {
                        { "Product", product }
                    });
            }
        }

        private async void OnCartClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(CartPage));
        }

        private async void OnBeautyAdvisorClicked(
            object sender, EventArgs e)
        {
            await Shell.Current.GoToAsync(
                nameof(BeautyAdvisorPage));
        }
    }
}
