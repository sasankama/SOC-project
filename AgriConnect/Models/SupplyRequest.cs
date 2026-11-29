using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Models
{
    public class SupplyRequest
    {
        public int Id { get; set; }

        [Required]
        public string FarmerId { get; set; } = string.Empty;

        [Required]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        public int Quantity { get; set; }

        [Required]
        public string DeliveryLocation { get; set; } = string.Empty;

        public DateTime PreferredDate { get; set; }
        public string Status { get; set; } = "Pending";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
