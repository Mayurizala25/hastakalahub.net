using Microsoft.AspNetCore.Mvc;
using HastkalaHub.Models;

namespace HastkalaHub.Controllers
{
    public class FeedbackController : Controller
    {
        public IActionResult Index()
        {
            // અહીં ViewModel ની જગ્યાએ ખાલી Feedback મોડેલ મોકલો
            var model = new HastkalaHub.Models.Feedback();
            return View(model);
        }

        [HttpPost]
        public IActionResult Index(FeedbackViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            TempData["Success"] = "Feedback submitted successfully!";
            ModelState.Clear();

            return View(new FeedbackViewModel());
        }
    }
}