
using SQLite;

namespace FINAL_PROJECT_GLAM.Models
{
    public class Product
    {
        [PrimaryKey, AutoIncrement]
        public int ProductID { get; set; }

        public string Name { get; set; } = "";

        public string Brand { get; set; } = "e.l.f.";

        public string Category { get; set; } = "";

        public string Description { get; set; } = "";

        public double Price { get; set; }

        public int Stock { get; set; }

        public string Image { get; set; } = "";

        public string Shades { get; set; } = "";

        public bool IsFeatured { get; set; } = false;
    }
}
