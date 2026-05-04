using Microsoft.AspNetCore.Mvc;
using HastkalaHub.Models;
using System.Collections.Generic;

namespace HastkalaHub.Controllers
{
    public class CheckoutController : Controller
    {
        // Dummy cart data (same as your cart)
        public static List<CartItem> cart = new List<CartItem>();
        public IActionResult Index()
        {
            return View(new Checkout());
        }

        [HttpPost]
        public IActionResult PlaceOrder(Checkout model)
        {
            if (!ModelState.IsValid)
            {
                return View("Index", model);
            }

            // Clear cart after order
            cart.Clear();

            TempData["Success"] = "Order placed successfully!";
            return RedirectToAction("Confirmation", "Order");
        }

        public IActionResult Success()
        {
            return View();
        }
    }
}