using HastkalaHub.Models;
using HastkalaHub.Data;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;
using System;

namespace HastkalaHub.Controllers
{
    public class CartController : Controller
    {
        public static List<ProductItem> cart = new List<ProductItem>();
        private readonly ApplicationDbContext _context;

        public CartController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index() => View(cart);

        public IActionResult Add(int id)
        {
            var existingItem = cart.FirstOrDefault(x => x.Id == id);
            if (existingItem != null) { existingItem.Quantity++; }
            else
            {
                var product = _context.Products.Find(id);
                if (product != null)
                {
                    cart.Add(new ProductItem
                    {
                        Id = product.Id,
                        Name = product.Name,
                        Price = product.Price,
                        Artisan = product.Artisan,
                        Image = product.Image,
                        Quantity = 1
                    });
                }
            }
            return RedirectToAction("Index");
        }

        public IActionResult Minus(int id)
        {
            var item = cart.FirstOrDefault(x => x.Id == id);
            if (item != null) { if (item.Quantity > 1) item.Quantity--; else cart.Remove(item); }
            return RedirectToAction("Index");
        }

        public IActionResult Remove(int id)
        {
            var item = cart.FirstOrDefault(x => x.Id == id);
            if (item != null) cart.Remove(item);
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Checkout()
        {
            if (cart.Count == 0) return RedirectToAction("Index");
            return View(new Checkout());
        }

        [HttpPost]
        public IActionResult PlaceOrder(Checkout details)
        {
            if (!ModelState.IsValid) return View("Checkout", details);

            // 🔥 FIX: Checkout → Order mapping
            var order = new Order
            {
                OrderNumber = "ORD-" + DateTime.Now.Ticks,
                CustomerName = details.FullName,
                ProductName = "Multiple Items",
                Amount = cart.Sum(x => x.Price * x.Quantity),
                PaymentStatus = "Paid",
                OrderStatus = "Processing",
                OrderDate = DateTime.Now
            };

            _context.Orders.Add(order);
            _context.SaveChanges();

            cart.Clear();
            return RedirectToAction("OrderSuccess");
        }

        public IActionResult OrderSuccess()
        {
            var model = new HastkalaHub.Models.OrderConfirmationViewModel
            {
                OrderNumber = Guid.NewGuid().ToString().Substring(0, 8).ToUpper(),
                EstimatedDelivery = DateTime.Now.AddDays(5)
            };

            return View(model);
        }
    }
}