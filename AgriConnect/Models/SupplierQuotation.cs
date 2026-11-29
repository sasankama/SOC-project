using System;
using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Models
{
    public class SupplierQuotation
    {
        public int Id { get; set; }

        [Required]
        public int SupplyRequestId { get; set; }

        [Required]
        public string SupplierId { get; set; } = string.Empty;

        [Required]
        public decimal QuotedPrice { get; set; }

        [Required]
        public int AvailableStock { get; set; }

        public string DeliveryEstimation { get; set; } = string.Empty;

        // Status can be: "Pending", "Accepted", "Rejected"
        public string Status { get; set; } = "Pending";
    }
}