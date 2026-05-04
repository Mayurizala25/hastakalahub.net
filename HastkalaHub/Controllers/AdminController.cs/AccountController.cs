using System;
using HastkalaHub.Models;
using HastkalaHub.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace HastkalaHub.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context) { _context = context; }

        // LOGIN
        [HttpGet]
        public IActionResult Login()
        {
            var admin = HttpContext.Session.GetString("AdminLogin");
            if (admin == "true")
            {
                // Already signed in — go to dashboard instead of showing login
                return RedirectToAction("Dashboard");
            }
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (email == "admin@hastalahub.com" && password == "123456")
            {
                HttpContext.Session.SetString("AdminLogin", "true");
                return RedirectToAction("Dashboard");
            }
            ViewBag.Error = "Invalid credentials";
            return View();
        }

        // LOGOUT
        [HttpPost]
        [Route("Admin/Logout")]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }

        public IActionResult Dashboard()
        {
            var model = new DashboardViewModel();

            // 1) Basic counts (null-safe)
            ViewBag.TotalUsers = _context.Users?.Count() ?? 0;
            ViewBag.TotalProducts = _context.Products?.Count() ?? 0;
            ViewBag.TotalOrders = _context.Orders?.Count() ?? 0;
            ViewBag.TotalCartItems = _context.CartItems?.Count() ?? 0;

            // --- Cart count (count all records in CartItems table) ---
            int cartCount = 0;
            try
            {
                cartCount = _context.CartItems != null ? _context.CartItems.Count() : 0;
            }
            catch
            {
                cartCount = 0;
            }
            ViewBag.TotalCartItems = cartCount;

            // --- Wishlist count (try common DbSet names, then scan DbSet<T> for element types containing "Wish") ---
            int wishlistCountResult = 0;
            var wishlistPropNames = new[] { "WishlistItems", "Wishlists", "Wishlist", "WishlistItem", "UserWishlists" };

            System.Reflection.PropertyInfo wishlistProp = null;
            foreach (var name in wishlistPropNames)
            {
                wishlistProp = _context.GetType().GetProperty(name);
                if (wishlistProp != null) break;
            }

            if (wishlistProp != null)
            {
                try
                {
                    var q = wishlistProp.GetValue(_context) as IQueryable<object>;
                    if (q != null) wishlistCountResult = q.Count();
                }
                catch
                {
                    wishlistCountResult = 0;
                }
            }
            else
            {
                // Fallback: find any DbSet<T> whose element type name contains "wish"
                try
                {
                    var props = _context.GetType().GetProperties();
                    var candidate = props.FirstOrDefault(p =>
                        p.PropertyType.IsGenericType &&
                        p.PropertyType.GetGenericTypeDefinition() == typeof(DbSet<>) &&
                        p.PropertyType.GetGenericArguments()[0].Name.ToLower().Contains("wish"));

                    if (candidate != null)
                    {
                        var q = candidate.GetValue(_context) as IQueryable<object>;
                        if (q != null) wishlistCountResult = q.Count();
                    }
                }
                catch
                {
                    wishlistCountResult = 0;
                }
            }

            ViewBag.TotalWishlist = wishlistCountResult;

            // 2) Recent orders (null-safe)
            var orders = _context.Orders;
            if (orders != null)
            {
                try
                {
                    var recent = orders
                        .OrderByDescending(o => o.OrderDate)
                        .Take(5)
                        .Select(o => new OrderEntry
                        {
                            OrderId = o.OrderNumber,
                            Customer = o.CustomerName,
                            Status = o.OrderStatus,
                            Price = o.Amount
                        }).ToList();

                    model.RecentOrders = recent;
                }
                catch
                {
                    model.RecentOrders = new List<OrderEntry>();
                }
            }
            else
            {
                model.RecentOrders = new List<OrderEntry>();
            }

            // 3) Top products by orders (null-safe)
            if (orders != null)
            {
                try
                {
                    var top = orders
                        .GroupBy(o => o.ProductName)
                        .Select(g => new TopProduct
                        {
                            Name = g.Key,
                            Sales = g.Count(),
                            Total = g.Sum(x => x.Amount)
                        })
                        .OrderByDescending(t => t.Sales)
                        .Take(5)
                        .ToList();

                    if (top == null || top.Count == 0)
                    {
                        var products = _context.Products;
                        top = (products != null)
                            ? products
                                .OrderByDescending(p => p.Id)
                                .Take(5)
                                .Select(p => new TopProduct { Name = p.Name, Sales = 0, Total = p.Price })
                                .ToList()
                            : new List<TopProduct>();
                    }
                    model.TopProducts = top;
                }
                catch
                {
                    model.TopProducts = new List<TopProduct>();
                }
            }
            else
            {
                var products = _context.Products;
                model.TopProducts = (products != null)
                    ? products
                        .OrderByDescending(p => p.Id)
                        .Take(5)
                        .Select(p => new TopProduct { Name = p.Name, Sales = 0, Total = p.Price })
                        .ToList()
                    : new List<TopProduct>();
            }

            // 4) Last 6 months revenue and labels (null-safe)
            if (orders != null)
            {
                try
                {
                    var now = DateTime.UtcNow;
                    var firstOfThisMonth = new DateTime(now.Year, now.Month, 1);
                    var startMonth = firstOfThisMonth.AddMonths(-5);

                    var monthLabels = new List<string>();
                    var monthRevenue = new List<decimal>();

                    for (int i = 0; i < 6; i++)
                    {
                        var m = startMonth.AddMonths(i);
                        monthLabels.Add(m.ToString("MMM"));
                        var rev = orders
                            .Where(o => o.OrderDate.Year == m.Year && o.OrderDate.Month == m.Month)
                            .Select(o => (decimal?)o.Amount)
                            .Sum() ?? 0m;
                        monthRevenue.Add(rev);
                    }

                    ViewBag.ChartLabels = monthLabels;
                    ViewBag.ChartData = monthRevenue;
                }
                catch
                {
                    ViewBag.ChartLabels = new List<string> { "Jan", "Feb", "Mar", "Apr", "May", "Jun" };
                    ViewBag.ChartData = new List<decimal> { 0, 0, 0, 0, 0, 0 };
                }
            }
            else
            {
                ViewBag.ChartLabels = new List<string> { "Jan", "Feb", "Mar", "Apr", "May", "Jun" };
                ViewBag.ChartData = new List<decimal> { 0, 0, 0, 0, 0, 0 };
            }

            // 5) Order status distribution (null-safe)
            if (orders != null)
            {
                try
                {
                    var statusGroups = orders
                        .GroupBy(o => o.OrderStatus)
                        .Select(g => new { Status = g.Key, Count = g.Count() })
                        .ToList();

                    var statusLabels = statusGroups.Select(s => s.Status ?? "Unknown").ToList();
                    var statusCounts = statusGroups.Select(s => s.Count).ToList();

                    ViewBag.StatusLabels = statusLabels;
                    ViewBag.StatusData = statusCounts;
                }
                catch
                {
                    ViewBag.StatusLabels = new List<string> { "Delivered", "Shipped", "Processing" };
                    ViewBag.StatusData = new List<int> { 0, 0, 0 };
                }
            }
            else
            {
                ViewBag.StatusLabels = new List<string> { "Delivered", "Shipped", "Processing" };
                ViewBag.StatusData = new List<int> { 0, 0, 0 };
            }

            // debug log
            Console.WriteLine($"[Admin Dashboard] Users:{ViewBag.TotalUsers}, Products:{ViewBag.TotalProducts}, Orders:{ViewBag.TotalOrders}, Cart:{ViewBag.TotalCartItems}, Wishlist:{ViewBag.TotalWishlist}");
            var labels = ViewBag.ChartLabels as List<string> ?? new List<string>();
            var data = ViewBag.ChartData as List<decimal> ?? new List<decimal>();
            Console.WriteLine($"[Admin Dashboard] ChartLabels:{string.Join(',', labels)} Data:{string.Join(',', data)}");

            return View(model);
        }

        // CATEGORIES
        public IActionResult ManageCategories()
        {
            var categories = _context.Categories.ToList();
            return View(categories);
        }

        // CATEGORY ADD KARVA MATE
        [HttpPost]
        public IActionResult AddCategory(Category data)
        {
            if (data != null)
            {
                // Navu add karo tyare default 0 products hoy
                data.ProductCount = 0;

                _context.Categories.Add(data);
                _context.SaveChanges();

                // Add thaya pachi farthi e j page par javu joye
                return RedirectToAction("ManageCategories");
            }
            return View("ManageCategories");
        }

        // CATEGORY DELETE KARVA MATE
        [HttpPost]
        public IActionResult DeleteCategory(int id)
        {
            var category = _context.Categories.Find(id);
            if (category != null)
            {
                _context.Categories.Remove(category);
                _context.SaveChanges();
            }
            return RedirectToAction("ManageCategories");
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            ViewBag.Categories = _context.Categories.Select(c => c.Name).ToList();
            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(ProductItem newProduct)
        {
            if (newProduct != null)
            {
                newProduct.Status = "active";
                _context.Products.Add(newProduct);
                _context.SaveChanges();

                // 🔥 ઓટોમેટિક કેટેગ્રી કાઉન્ટ અપડેટ
                var cat = _context.Categories.FirstOrDefault(c => c.Name == newProduct.Category);
                if (cat != null)
                {
                    cat.ProductCount = _context.Products.Count(p => p.Category == newProduct.Category);
                    _context.SaveChanges();
                }
                return RedirectToAction("ManageProducts");
            }
            return RedirectToAction("ManageProducts");
        }

        [HttpPost]
        public IActionResult ToggleStatus(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                // જો active હોય તો inactive કરો, અને જો inactive હોય તો active કરો
                product.Status = (product.Status == "active") ? "inactive" : "active";
                _context.SaveChanges();
            }
            return RedirectToAction("ManageProducts");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            var product = _context.Products.Find(id);
            if (product != null)
            {
                var categoryName = product.Category; // કેટેગરીનું નામ રહીશે કેાથી કાઉન્ટ અપડેટ થાય
                _context.Products.Remove(product);
                _context.SaveChanges();

                // પ્રોડક્ટ ડીલીટ થયાયા પછી કેટેગરી કાઉન્ટ અપડેટ કરો
                var cat = _context.Categories.FirstOrDefault(c => c.Name == categoryName);
                if (cat != null)
                {
                    cat.ProductCount = _context.Products.Count(p => p.Category == categoryName);
                    _context.SaveChanges();
                }
            }
            return RedirectToAction("ManageProducts");
        }

        // ૧. એડિટ પેજ પર ડેટા જણાવી
            [HttpGet]
            public IActionResult EditProduct(int id)
            {
                var product = _context.Products.Find(id);
                if (product == null) return NotFound();

                // ડ્રોપડાઉન માટે કેટેગરીનું લિસ્ટ મોકલો
                ViewBag.Categories = _context.Categories.Select(c => c.Name).ToList();
                return View(product);
            }

            // ૨. સુધારેલા ડેટા સેવિંગ કરવા માટે
            [HttpPost]
            public IActionResult EditProduct(ProductItem updatedProduct)
            {
                if (updatedProduct != null)
                {
                    _context.Products.Update(updatedProduct);
                    _context.SaveChanges();

                    // કેટેગરીનો કાઉન્ટ ફરીથી સિંક કરો
                    var cat = _context.Categories.FirstOrDefault(c => c.Name == updatedProduct.Category);
                    if (cat != null)
                    {
                        cat.ProductCount = _context.Products.Count(p => p.Category == updatedProduct.Category);
                        _context.SaveChanges();
                    }
                    return RedirectToAction("ManageProducts");
                }
                return View(updatedProduct);
            }

            // ================== USERS & MESSAGES ==================
            public IActionResult ManageUsers()
            {
                // load users
                var users = _context.Users.ToList();

                // load orders once (null-safe)
                var orders = _context.Orders?.ToList() ?? new List<Order>();

                foreach (var u in users)
                {
                    int count = 0;

                    // Preferred: if Orders table has a UserId FK, use it
                    // (uncomment the next line if your Order entity contains UserId)
                    // count = orders.Count(o => o.UserId == u.Id);

                    // Fallback: match by CustomerName if UserId is not present in Order
                    try
                    {
                        if (orders.Any())
                        {
                            count = orders.Count(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName == u.FullName);
                        }
                    }
                    catch
                    {
                        count = 0;
                    }

                    u.OrderCount = count;
                }

                return View(users);
            }

        // Replace the existing UserDetails(int id) method with this minimal update
        public IActionResult UserDetails(int id)
        {
            var user = _context.Users.Find(id);
            if (user == null) return NotFound();

            int totalOrders;
            try
            {
                totalOrders = GetOrderCountForUser(id, user.FullName);
            }
            catch
            {
                totalOrders = 0;
            }

            ViewBag.TotalOrders = totalOrders;
            return View(user);
        }

        [HttpPost]
        public IActionResult DeleteUser(int id)
        {
            var user = _context.Users.Find(id);
            if (user != null) { _context.Users.Remove(user); _context.SaveChanges(); }
            return RedirectToAction("ManageUsers");
        }

        public IActionResult ManageMessages()
        {
            return View(_context.ContactMessages.OrderByDescending(m => m.CreatedDate).ToList());
        }

        // ================== ORDERS & FEEDBACK ==================
        public IActionResult OrdersManagement(string status)
        {
            var orders = _context.Orders.AsQueryable();
            if (!string.IsNullOrEmpty(status) && status != "All")
                orders = orders.Where(o => o.OrderStatus == status);

            return View(orders.OrderByDescending(o => o.Id).ToList());
        }

        public IActionResult OrderDetails(string id)
        {
            var order = _context.Orders.FirstOrDefault(o => o.OrderNumber == id || o.Id.ToString() == id);
            return order == null ? NotFound() : View(order);
        }

        [HttpPost]
        public IActionResult UpdateOrderStatus(int orderId, string newStatus)
        {
            var order = _context.Orders.Find(orderId);
            if (order != null) { order.OrderStatus = newStatus; _context.SaveChanges(); }
            return RedirectToAction("OrdersManagement");
        }

        public IActionResult ManageFeedback()
        {
            return View(_context.Feedbacks.OrderByDescending(f => f.CreatedAt).ToList());
        }

        public IActionResult ManageProducts(string searchTerm, string category)
        {
            var productsQuery = _context.Products?.AsQueryable() ?? Enumerable.Empty<ProductItem>().AsQueryable();
            var categories = _context.Categories?.Select(c => c.Name).ToList() ?? new List<string>();

            if (!string.IsNullOrEmpty(searchTerm))
            {
                productsQuery = productsQuery.Where(p => (p.Name != null && p.Name.Contains(searchTerm)) || (p.Artisan != null && p.Artisan.Contains(searchTerm)));
            }

            if (!string.IsNullOrEmpty(category) && category != "all")
            {
                productsQuery = productsQuery.Where(p => p.Category == category);
            }

            var model = new ProductViewModel
            {
                Products = productsQuery.ToList(),
                Categories = categories,
                SearchTerm = searchTerm,
                SelectedCategory = category ?? "all"
            };

            return View(model);
        }

        // Add or replace this action inside the AdminController class.
        // Minimal route attribute so URL /Admin/UpdateUserStatus/4 works and asp-route-id can also produce query string.
        [HttpGet]
        [Route("Admin/UpdateUserStatus/{id}")]
        public IActionResult UpdateUserStatus(int id, string status)
        {
            if (string.IsNullOrWhiteSpace(status))
            {
                return BadRequest();
            }

            var user = _context.Users.Find(id);
            if (user == null)
            {
                return NotFound();
            }

            // Update status and save
            user.Status = status;
            _context.Users.Update(user);
            _context.SaveChanges();

            return RedirectToAction("ManageUsers");
        }
        // Add this private helper inside the AdminController class (near other methods)
        // Minimal, robust helper: tries several candidate FK names (int or string), then falls back to CustomerName match.
        private int GetOrderCountForUser(int userId, string userFullName)
        {
            var orderQuery = _context.Orders.AsQueryable();

            // Candidate property names that might contain the user id in the Orders table
            var candidateNames = new[] { "UserId", "ApplicationUserId", "User_Id", "CustomerId" };

            foreach (var propName in candidateNames)
            {
                try
                {
                    // Try integer FK
                    var cntInt = orderQuery.Count(o => EF.Property<int?>(o, propName) == userId);
                    return cntInt;
                }
                catch
                {
                    // ignore and try string FK next
                }

                try
                {
                    // Try string FK (some apps store GUIDs or strings)
                    var cntStr = orderQuery.Count(o => EF.Property<string>(o, propName) == userId.ToString());
                    return cntStr;
                }
                catch
                {
                    // ignore and continue
                }
            }

            // Fallback: match using CustomerName if nothing else is mapped
            try
            {
                return orderQuery.Count(o => !string.IsNullOrEmpty(o.CustomerName) && o.CustomerName == userFullName);
            }
            catch
            {
                return 0;
            }
        }

        [HttpGet]
        public IActionResult CategoryProducts(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                return NotFound();

            // Products use a string Category property in this project.
            var products = _context.Products
                .Where(p => p.Category == name)
                .ToList();

            ViewBag.CategoryName = name;
            return View(products);
        }
    }
}