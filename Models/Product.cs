namespace RadianceHub.Models
{
    public class Product
    {
        public int Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public decimal Price { get; set; }

        public string Category { get; set; } = string.Empty;   // skincare type

        public string SkinType { get; set; } = string.Empty;   // oily/dry/combo

        public string Brand { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;
    }
}