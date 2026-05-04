using Microsoft.AspNetCore.Mvc;
using System;

namespace HastkalaHub.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Confirmation()
        {
            // Generate Order Number
            string orderNumber = "HK" + DateTime.Now.Ticks.ToString().Substring(10);

            // Delivery Date (7 days later)
            string deliveryDate = DateTime.Now.AddDays(7).ToString("dd MMMM yyyy");

            ViewBag.OrderNumber = orderNumber;
            ViewBag.DeliveryDate = deliveryDate;

            return View();
        }
    }
}