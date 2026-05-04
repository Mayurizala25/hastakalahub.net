using System.ComponentModel.DataAnnotations;

namespace HastkalaHub.Models
{
    public class ForgotPasswordViewModel
    {
        [Required(ErrorMessage = "ઈમેલ લખવો જરૂરી છે")]
        [EmailAddress(ErrorMessage = "સાચું ઈમેલ આઈડી નાખો")]
        public string Email { get; set; } = "";
    }
}