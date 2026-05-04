using System.Diagnostics;
using HastkalaHub.Models;
using HastkalaHub.Data; // Database context માટે જરૂરી
using Microsoft.AspNetCore.Mvc;

namespace HastkalaHub.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ApplicationDbContext _context; // આ લાઈન ઉમેરવી જરૂરી છે

        // Constructor માં context ઉમેરવો પડે
        public HomeController(ILogger<HomeController> logger, ApplicationDbContext context)
        {
            _logger = logger;
            _context = context;
        }

        public IActionResult Index() => View();
        public IActionResult About() => View();
        public IActionResult Privacy() => View();

        public IActionResult Contact()
        {
            return View();
        }

        // ફક્ત એક જ POST મેથડ રાખવી (ડેટાબેઝ સેવિંગ માટે)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Contact(ContactMessage model)
        {
            if (ModelState.IsValid)
            {
                _context.ContactMessages.Add(model); // ડેટાબેઝમાં એડ થશે
                await _context.SaveChangesAsync(); // સેવ થશે

                TempData["Success"] = "Your message has been sent successfully!"; // સફળતાનો મેસેજ
                return RedirectToAction("Contact");
            }
            return View(model);
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel
            {
                RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier
            });
        }
    }
}