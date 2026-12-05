using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Models
{
    public class CropListing
    {
        public int Id { get; set; }

        [Required]
        public string FarmerId { get; set; } = string.Empty;

        [Required]
        public string CropName { get; set; } = string.Empty;

        [Required]
        public decimal QuantityKg { get; set; }

        [Required]
        public decimal PricePerKg { get; set; }

        [Required]
        [MaxLength(20)]
        public string Status { get; set; } = "Pending";

        public string Description { get; set; } = string.Empty;

        public DateTime PostedDate { get; set; } = DateTime.UtcNow;
    }
}