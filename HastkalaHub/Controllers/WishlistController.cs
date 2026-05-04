using Microsoft.AspNetCore.Mvc;
using HastkalaHub.Data;
using HastkalaHub.Models;
using System.Collections.Generic;
using System.Linq;

namespace HastkalaHub.Controllers
{
    public class WishlistController : Controller
    {
        // Static list to store wishlist items
        public static List<ProductItem> WishlistItems = new List<ProductItem>();
        private readonly ApplicationDbContext _context;

        public WishlistController(ApplicationDbContext context)
        {
            _context = context;
        }

        // આ મેથડ તે લિંક સાથે મેચ થશે: /Wishlist/Add/3
        public IActionResult Add(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null && !WishlistItems.Any(p => p.Id == id))
            {
                WishlistItems.Add(product);
            }
            return RedirectToAction("Index");
        }

        public IActionResult Index()
        {
            return View(WishlistItems);
        }
        public IActionResult Remove(int id)
        {
            var item = WishlistItems.FirstOrDefault(x => x.Id == id);
            if (item != null)
            {
                WishlistItems.Remove(item);
            }
            return RedirectToAction("Index");
        }
    }
}