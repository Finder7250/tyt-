using System.ComponentModel.DataAnnotations.Schema;
using System.IO;

namespace ElectronicsShop.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public decimal Price { get; set; }

        public string ImagePath { get; set; } = string.Empty;

        public int CategoryId { get; set; }
        public Category? Category { get; set; }
        public int StockQuantity { get; set; }
        public bool IsActive { get; set; } = true;

        [NotMapped]
        public string FullImagePath =>
            string.IsNullOrWhiteSpace(ImagePath)
                ? string.Empty
                : Path.Combine(System.AppDomain.CurrentDomain.BaseDirectory, ImagePath.Replace('/', '\\'));
    }
}