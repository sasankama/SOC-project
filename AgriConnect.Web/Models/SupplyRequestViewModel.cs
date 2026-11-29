using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AgriConnect.Web.Models
{
    public class SupplyRequestViewModel
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [Required]
        [JsonPropertyName("farmerId")]
        public string FarmerId { get; set; } = string.Empty;

        [Required]
        [JsonPropertyName("itemName")]
        public string ItemName { get; set; } = string.Empty;

        [Range(1, int.MaxValue)]
        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [Required]
        [JsonPropertyName("deliveryLocation")]
        public string DeliveryLocation { get; set; } = string.Empty;

        [JsonPropertyName("preferredDate")]
        public DateTime PreferredDate { get; set; } = DateTime.Today.AddDays(7);

        [JsonPropertyName("status")]
        public string Status { get; set; } = "Pending";
    }
}