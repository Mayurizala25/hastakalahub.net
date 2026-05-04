using Microsoft.AspNetCore.Mvc;

namespace HastkalaHub.Controllers
{
    public class Register : Controller
    {
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult ForgotPassword()
        {
            return View();
        }


        
    }
}