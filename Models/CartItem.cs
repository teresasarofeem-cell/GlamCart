
using SQLite;

namespace FINAL_PROJECT_GLAM.Models
{
    public class CartItem
    {
        [PrimaryKey, AutoIncrement]
        public int CartItemID { get; set; }

        public int UserID { get; set; }

        public int ProductID { get; set; }

        public string Shade { get; set; } = "";

        public int Quantity { get; set; } = 1;
    }
}
