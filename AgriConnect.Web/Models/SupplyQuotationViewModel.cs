using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace AgriConnect.Web.Models
{
    public class SupplyQuotationViewModel
    {
        [JsonPropertyName("supplyRequestId")]
        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [JsonPropertyName("farmerId")]
        public string FarmerId { get; set; } = string.Empty;

        [JsonPropertyName("itemName")]
        public string ItemName { get; set; } = string.Empty;

        [JsonPropertyName("quantity")]
        public int Quantity { get; set; }

        [JsonPropertyName("deliveryLocation")]
        public string DeliveryLocation { get; set; } = string.Empty;

        [JsonPropertyName("preferredDate")]
        public DateTime PreferredDate { get; set; }

        [JsonPropertyName("supplierId")]
        public string SupplierId { get; set; } = string.Empty;

        [JsonPropertyName("quotedPrice")]
        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal QuotedPrice { get; set; }

        [JsonPropertyName("availableStock")]
        [Range(1, int.MaxValue)]
        public int AvailableStock { get; set; }

        [JsonPropertyName("deliveryEstimation")]
        [Required]
        public string DeliveryEstimation { get; set; } = string.Empty;
    }
}
