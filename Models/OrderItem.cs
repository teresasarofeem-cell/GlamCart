
using SQLite;

namespace FINAL_PROJECT_GLAM.Models
{
    public class OrderItem
    {
        [PrimaryKey, AutoIncrement]
        public int OrderItemID { get; set; }

        public int OrderID { get; set; }

        public int ProductID { get; set; }

        public int Quantity { get; set; }

        public double Price { get; set; }

        public string Shade { get; set; } = "";
    }
}
