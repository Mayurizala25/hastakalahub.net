using System.Collections.Generic;

namespace HastkalaHub.Models
{
    public class DashboardViewModel
    {
        public List<OrderEntry> RecentOrders { get; set; } = new List<OrderEntry>();
        public List<TopProduct> TopProducts { get; set; } = new List<TopProduct>();
    }

    public class OrderEntry
    {
        public string OrderId { get; set; }
        public string Customer { get; set; }
        public string Status { get; set; }
        public decimal Price { get; set; }
    }

    public class TopProduct
    {
        public string Name { get; set; }
        public int Sales { get; set; }
        public decimal Total { get; set; }
    }
    // Models/AdminViewModels.cs
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public string Artisan { get; set; }
        public int Stock { get; set; }
        public string Status { get; set; } // Active/Inactive
    }

    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string ImageUrl { get; set; }
        public int ProductCount { get; set; }
        public string Status { get; set; }
    }

    public class OrderViewModel
    {
        public string OrderId { get; set; }
        public string User { get; set; }
        public string Product { get; set; }
        public decimal Amount { get; set; }
        public string PaymentStatus { get; set; } // Paid, Pending, Failed
        public string OrderStatus { get; set; } // Processing, Shipped, Delivered, Cancelled
        public DateTime Date { get; set; }
    }
}