using HastkalaHub.Data;
using HastkalaHub.Models;
using MailKit.Net.Smtp;
using Microsoft.AspNetCore.Mvc;
using MimeKit;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;

namespace HastkalaHub.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IConfiguration _configuration;

        public AccountController(ApplicationDbContext context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        // --- Register (Get) ---
        [HttpGet]
        public IActionResult Register() => View();

        // --- Register (Post) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(User user)
        {
            if (ModelState.IsValid)
            {
                var existingUser = _context.Users.FirstOrDefault(u => u.Email == user.Email);
                if (existingUser != null)
                {
                    ModelState.AddModelError("Email", "Email is already registered.");
                    return View(user);
                }

                user.RegistrationDate = DateTime.Now;
                user.Status = "Active";

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // After registration redirect to login
                return RedirectToAction("Login", "Account");
            }
            return View(user);
        }

        // --- Login (Get) ---
        [HttpGet]
        public IActionResult Login() => View();

        // --- Login (Post) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            if (email == "admin@hastakalahub.com" && password == "123456")
            {
                // keep admin behavior as-is
                return RedirectToAction("Dashboard", "Admin");
            }

            var user = _context.Users.FirstOrDefault(u => u.Email == email && u.Password == password);

            if (user != null)
            {
                // Set session values to keep user logged in
                HttpContext.Session.SetInt32("UserId", user.Id);
                HttpContext.Session.SetString("UserEmail", user.Email);
                HttpContext.Session.SetString("UserFullName", user.FullName);

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Invalid Email or Password";
            return View();
        }

        // --- Logout ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Logout()
        {
            HttpContext.Session.Remove("UserId");
            HttpContext.Session.Remove("UserEmail");
            HttpContext.Session.Remove("UserFullName");
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        // --- Edit Profile (Get) ---
        [HttpGet]
        public IActionResult EditProfile()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            var user = _context.Users.Find(userId.Value);
            if (user == null) return NotFound();

            // Do not display current password in the form
            user.Password = "";

            return View(user);
        }

        // --- Edit Profile (Post) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditProfile(User model)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("Login");

            if (!ModelState.IsValid) return View(model);

            var user = _context.Users.Find(userId.Value);
            if (user == null) return NotFound();

            // If changing email, ensure uniqueness
            if (!string.Equals(user.Email, model.Email, StringComparison.OrdinalIgnoreCase))
            {
                var exists = _context.Users.Any(u => u.Email == model.Email && u.Id != user.Id);
                if (exists)
                {
                    ModelState.AddModelError("Email", "Email already in use.");
                    return View(model);
                }
            }

            user.FullName = model.FullName;
            user.Email = model.Email;
            if (!string.IsNullOrWhiteSpace(model.Password))
            {
                user.Password = model.Password;
            }

            _context.Users.Update(user);
            _context.SaveChanges();

            // Update session names
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("UserFullName", user.FullName);

            ViewBag.Message = "Profile updated successfully.";
            return View(user);
        }

        // --- Forgot Password (Get) ---
        [HttpGet]
        public IActionResult ForgotPassword() => View();

        // --- Forgot Password (Post) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ForgotPassword(ForgotPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            var user = _context.Users.FirstOrDefault(u => u.Email == model.Email);
            if (user == null)
            {
                ModelState.AddModelError("Email", "Email not found.");
                return View(model);
            }

            try
            {
                // Generate secure 6-digit OTP
                var otp = System.Security.Cryptography.RandomNumberGenerator.GetInt32(100000, 1000000).ToString();

                // Persist OTP and expiry (short-lived for testing)
                user.PasswordResetToken = otp;
                user.PasswordResetExpiry = DateTime.UtcNow.AddMinutes(5); // valid 5 minutes
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                // For development/testing: show OTP on screen instead of sending email
                ViewBag.Message = "OTP generated — valid for 5 minutes (shown below for testing).";
                ViewBag.Otp = otp;

                Console.WriteLine($"[ForgotPassword-DEV] OTP for {user.Email}: {otp} (expires {user.PasswordResetExpiry})");

                return View();
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine($"[ForgotPassword] Error generating OTP for {model.Email}: {ex}");
                ModelState.AddModelError("", "Unable to generate OTP. " + ex.Message);
                return View(model);
            }
        }

        // --- Reset Password (Get) ---
        // Accept optional token: if token is null/empty return the Reset view so user can enter OTP manually.
        [HttpGet]
        public IActionResult ResetPassword(string token)
        {
            // If token provided, prefill the model; if not, return empty model so user can enter OTP
            var vm = new ResetPasswordViewModel { Token = token ?? string.Empty };
            return View(vm);
        }

        // --- Reset Password (Post) ---
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetPassword(ResetPasswordViewModel model)
        {
            if (!ModelState.IsValid) return View(model);

            // Find user by token (works for OTP or link token)
            var user = _context.Users.FirstOrDefault(u =>
                !string.IsNullOrEmpty(u.PasswordResetToken)
                && u.PasswordResetToken == model.Token
                && u.PasswordResetExpiry != null
                && u.PasswordResetExpiry > DateTime.UtcNow);

            if (user == null)
            {
                return View("ResetPasswordInvalid");
            }

            user.Password = model.NewPassword;
            user.PasswordResetToken = null;
            user.PasswordResetExpiry = null;

            _context.Users.Update(user);
            _context.SaveChanges();

            TempData["ResetSuccess"] = "Password reset successful. Please log in.";
            return RedirectToAction("Login");
        }
    }
}
