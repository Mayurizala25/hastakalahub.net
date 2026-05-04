namespace HastkalaHub.Models
{
    using System.ComponentModel.DataAnnotations;

    public class Checkout
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Full Name is required")]
        public string FullName { get; set; }

        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }
        [Required]
        public string Phone { get; set; }

        [Required(ErrorMessage = "Address is required")]
        public string Address { get; set; }

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; }

        [Required(ErrorMessage = "State is required")]
        public string State { get; set; }

        [Required(ErrorMessage = "Pincode is required")]
        public string Pincode { get; set; }

        // ✅ આ નવી લાઈન ઉમેરો
        public string Country { get; set; } = "India";
    }
}