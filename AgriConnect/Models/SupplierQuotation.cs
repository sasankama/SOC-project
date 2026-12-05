using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Models
{
    public class SupplierQuotation
    {
        public int Id { get; set; }

        [Range(1, int.MaxValue)]
        public int SupplyRequestId { get; set; }

        [Required]
        public string SupplierId { get; set; } = string.Empty;

        [Range(typeof(decimal), "0.01", "9999999999999999.99")]
        public decimal QuotedPrice { get; set; }

        [Range(1, int.MaxValue)]
        public int AvailableStock { get; set; }

        [Required]
        public string DeliveryEstimation { get; set; } = string.Empty;

        // Status can be: "Pending", "Accepted", "Rejected"
        public string Status { get; set; } = "Pending";
    }
}