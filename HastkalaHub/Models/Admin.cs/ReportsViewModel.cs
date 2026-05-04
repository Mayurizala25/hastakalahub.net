namespace HastkalaHub.Models
{
    public class CategoryPerformance
    {
        public string Category { get; set; }
        public int Products { get; set; }
        public string Revenue { get; set; }
        public double Growth { get; set; }
    }

    public class ReportsViewModel
    {
        // કી મેટ્રિક્સ
        public string RevenueGrowth { get; set; } = "24.3%";
        public int ProductSales { get; set; } = 2341;
        public int UserGrowth { get; set; } = 206;
        public string ConversionRate { get; set; } = "3.2%";

        // ટેબલ ડેટા
        public List<CategoryPerformance> TopCategories { get; set; }
    }
}