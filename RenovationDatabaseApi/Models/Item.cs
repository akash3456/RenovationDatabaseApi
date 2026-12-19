using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;

namespace RenovationDatabaseApi.Models
{
    public class Item
    {        
        public Guid Id { get; set; }

        public string ProductName { get; set; } = string.Empty;

        public int Width { get; set; }

        public int Height { get; set; }

        [Required]
        [Range(1,9999)]
        public int Quantity { get; set; }


        public string Material { get; set; } = string.Empty;

        [Required]
        [Range(0.01,9999)]
        public double Price { get; set; }

        [Required]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Letters only")]
        public string SupplierName { get; set; } = string.Empty;

        public string Unit { get; set; } = string.Empty;

        public int? RoomType { get; set; }

        public DateTime Stamped { get; set; }
    }
}
