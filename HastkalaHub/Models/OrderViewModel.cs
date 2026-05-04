using System;

namespace HastkalaHub.Models
{
    public class Order
    {
        public int Id { get; set; }

        public string OrderNumber { get; set; }

        public string CustomerName { get; set; }

        public string ProductName { get; set; }

        public decimal Amount { get; set; }

        public string PaymentStatus { get; set; }

        public string OrderStatus { get; set; }

        public DateTime OrderDate { get; set; }
    }
}