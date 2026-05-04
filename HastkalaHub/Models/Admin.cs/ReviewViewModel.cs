namespace HastkalaHub.Models
{
    public class ReviewItem
    {
        public string Id { get; set; }
        public string User { get; set; }
        public string Product { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; } // approved, pending, rejected
    }

    public class ReviewViewModel
    {
        public List<ReviewItem> Reviews { get; set; }
        public double AverageRating { get; set; }
        public string SearchTerm { get; set; }
        public string FilterStatus { get; set; }
    }
}