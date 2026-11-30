
namespace FINAL_PROJECT_GLAM.Models
{
    public class CartDisplayItem
    {
        public int CartItemID { get; set; }

        public int ProductID { get; set; }

        public string Name { get; set; } = "";

        public string Image { get; set; } = "";

        public string Shade { get; set; } = "";

        public int Quantity { get; set; }

        public double Price { get; set; }

        public double Subtotal => Price * Quantity;

        public string PriceText => $"${Price:F2} each";

        public string SubtotalText => $"${Subtotal:F2}";

        public string QuantityText => $"Quantity: {Quantity}";

        public string ShadeText =>
            string.IsNullOrWhiteSpace(Shade)
                ? "No shade selection"
                : $"Shade: {Shade}";
    }
}
