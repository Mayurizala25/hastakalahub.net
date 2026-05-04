namespace HastkalaHub.Models   // ✅ MUST ADD THIS
{
    public class WishlistItem
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Artisan { get; set; }
        public int Price { get; set; }
        public string Image { get; set; }
    }
}