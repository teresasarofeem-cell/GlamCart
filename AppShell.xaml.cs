
using FINAL_PROJECT_GLAM.Views;

namespace FINAL_PROJECT_GLAM
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute(
                nameof(RegisterPage),
                typeof(RegisterPage));

            Routing.RegisterRoute(
                nameof(HomePage),
                typeof(HomePage));

            Routing.RegisterRoute(
                nameof(ProductDetailsPage),
                typeof(ProductDetailsPage));

            Routing.RegisterRoute(
                nameof(CartPage),
                typeof(CartPage));

            Routing.RegisterRoute(
                nameof(CheckoutPage),
                typeof(CheckoutPage));

            Routing.RegisterRoute(
                nameof(OrderConfirmationPage),
                typeof(OrderConfirmationPage));

            Routing.RegisterRoute(
                nameof(AdminDashboardPage),
                typeof(AdminDashboardPage));

            Routing.RegisterRoute(
                nameof(ManageProductsPage),
                typeof(ManageProductsPage));

            Routing.RegisterRoute(
                nameof(ProductEditorPage),
                typeof(ProductEditorPage));

            Routing.RegisterRoute(
                nameof(ManageOrdersPage),
                typeof(ManageOrdersPage));

            Routing.RegisterRoute(
                nameof(BeautyAdvisorPage),
                typeof(BeautyAdvisorPage));
        }
    }
}
