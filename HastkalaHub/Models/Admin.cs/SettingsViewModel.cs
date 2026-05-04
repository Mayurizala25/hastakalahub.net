namespace HastkalaHub.Models
{
    public class SettingsViewModel
    {
        // Profile Settings
        public string FullName { get; set; } = "Admin User";
        public string Email { get; set; } = "admin@hastalahub.com";
        public string Phone { get; set; } = "+91 98765 43210";
        public string Role { get; set; } = "Super Admin";

        // Security
        public string CurrentPassword { get; set; }
        public string NewPassword { get; set; }
        public bool EnableTwoFactor { get; set; }

        // Platform
        public string PlatformName { get; set; } = "HastkalaHub";
        public string SupportEmail { get; set; } = "support@hastalahub.com";
        public string DefaultLanguage { get; set; } = "English";
        public string Currency { get; set; } = "INR (₹)";
    }
}