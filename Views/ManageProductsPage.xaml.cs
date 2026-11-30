
using FINAL_PROJECT_GLAM.Helpers;
using FINAL_PROJECT_GLAM.Models;
using FINAL_PROJECT_GLAM.Services;
using Microsoft.Extensions.DependencyInjection;

namespace FINAL_PROJECT_GLAM.Views
{
    public partial class ManageProductsPage : ContentPage
    {
        private readonly DatabaseService databaseService;

        public ManageProductsPage()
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
                    "Only administrators can manage products.",
                    "OK");

                await Shell.Current.GoToAsync("..");
                return;
            }

            await LoadProductsAsync();
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                var products =
                    await databaseService.GetProductsAsync();

                ProductsCollectionView.ItemsSource =
                    products.OrderBy(p => p.Name).ToList();
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Could not load products: " + ex.Message,
                    "OK");
            }
        }

        private async void OnAddProductClicked(
            object sender, EventArgs e)
        {
            if (!SessionHelper.IsAdmin)
                return;

            await Shell.Current.GoToAsync(
                nameof(ProductEditorPage));
        }

        private async void OnEditProductClicked(
            object sender, EventArgs e)
        {
            if (!SessionHelper.IsAdmin)
                return;

            if (sender is not Button button ||
                button.CommandParameter is not Product product)
                return;

            await Shell.Current.GoToAsync(
                nameof(ProductEditorPage),
                new Dictionary<string, object>
                {
                    { "ProductID", product.ProductID }
                });
        }

        private async void OnDeleteProductClicked(
            object sender, EventArgs e)
        {
            if (!SessionHelper.IsAdmin)
                return;

            if (sender is not Button button ||
                button.CommandParameter is not Product product)
                return;

            bool confirm = await DisplayAlert(
                "Delete Product",
                $"Are you sure you want to delete {product.Name}?",
                "Delete",
                "Cancel");

            if (!confirm)
                return;

            try
            {
                await databaseService.DeleteProductAsync(product);

                await DisplayAlert(
                    "Deleted",
                    $"{product.Name} was deleted successfully.",
                    "OK");

                await LoadProductsAsync();
            }
            catch (Exception ex)
            {
                await DisplayAlert(
                    "Error",
                    "Could not delete product: " + ex.Message,
                    "OK");
            }
        }
    }
}
