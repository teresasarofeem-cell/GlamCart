
using SQLite;

namespace FINAL_PROJECT_GLAM.Models
{
    public class Order
    {
        [PrimaryKey, AutoIncrement]
        public int OrderID { get; set; }

        public int UserID { get; set; }

        public DateTime OrderDate { get; set; }
            = DateTime.Now;

        public double TotalAmount { get; set; }

        public string Status { get; set; }
            = "Placed";

        public string FullName { get; set; } = "";

        public string ShippingAddress { get; set; } = "";
    }
}
