using System.Collections.Generic;

namespace HastkalaHub.Models
{
    public class CategoryItem
    {
        public int Id { get; set; }

        public string Name { get; set; }

        public string Image { get; set; }

        public int ProductCount { get; set; }

        public string Status { get; set; }

        // ✅ NEW CONNECTION
        public List<ProductItem> Products { get; set; }
    }

    public class CategoryViewModel
    {
        public List<CategoryItem> Categories { get; set; }

        public string SearchTerm { get; set; }

        public List<ProductItem> Products { get; set; }
    }
}