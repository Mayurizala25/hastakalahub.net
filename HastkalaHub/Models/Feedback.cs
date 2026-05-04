namespace HastkalaHub.Models
{
    public class Feedback
    {
        public int Id { get; set; }
        public int Rating { get; set; } // 1 to 5
        public string Type { get; set; } = string.Empty; // General, Product, etc.
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}