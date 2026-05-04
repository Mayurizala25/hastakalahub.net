using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using HastkalaHub.Data;
using HastkalaHub.Models;
using System.Linq;

namespace HastkalaHub.Controllers
{
    public class ProductController : Controller
    {
        private readonly ApplicationDbContext _context;

        public ProductController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string searchTerm, string category, string sortBy)
        {
            var productsQuery = _context.Products.AsQueryable();

            // ૧. સર્ચ ફિલ્ટર
            if (!string.IsNullOrEmpty(searchTerm))
            {
                productsQuery = productsQuery.Where(p => p.Name.Contains(searchTerm) || p.Artisan.Contains(searchTerm));
            }

            // ૨. કેટેગરી ફિલ્ટર
            if (!string.IsNullOrEmpty(category) && category != "All")
            {
                productsQuery = productsQuery.Where(p => p.Category == category);
            }

            // ૩. સોર્ટિંગ લોજિક (Featured, Price, Rating)
            ViewBag.CurrentSort = sortBy;
            switch (sortBy)
            {
                case "PriceLow":
                    productsQuery = productsQuery.OrderBy(p => p.Price);
                    break;
                case "PriceHigh":
                    productsQuery = productsQuery.OrderByDescending(p => p.Price);
                    break;
                case "Rating":
                    productsQuery = productsQuery.OrderByDescending(p => p.Rating);
                    break;
                case "NameAZ":
                    productsQuery = productsQuery.OrderBy(p => p.Name);
                    break;
                default:
                    break;
            }

            // ૪. ViewModel માં ડેટા ભરો
            var viewModel = new ProductViewModel
            {
                Products = productsQuery.ToList(),
                Categories = _context.Products.Select(p => p.Category).Distinct().ToList(),
                SearchTerm = searchTerm,
                SelectedCategory = category
            };

            return View(viewModel);
        }
    }
}