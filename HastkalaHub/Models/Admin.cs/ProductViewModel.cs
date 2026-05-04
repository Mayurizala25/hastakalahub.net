using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace HastkalaHub.Models
{
    public class ProductItem
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = "";

        public decimal Price { get; set; }

        public string Category { get; set; } = ""; // (old system same rakhyu)

        public string Artisan { get; set; } = "";

        public int Stock { get; set; }

        public string Status { get; set; } = "";

        public string Image { get; set; } = "";

        public double Rating { get; set; }

        public string Description { get; set; } = "";

        public int Quantity { get; set; } = 1;

        
    }

    public class ProductViewModel
    {
        public List<ProductItem> Products { get; set; } = new List<ProductItem>();

        public List<string> Categories { get; set; } = new List<string>();

        public string SearchTerm { get; set; } = "";

        public string SelectedCategory { get; set; } = "";

        public ProductItem Product { get; set; } = new ProductItem();

    }
}