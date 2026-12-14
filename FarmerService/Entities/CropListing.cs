
using System;

namespace FarmerService.Entities
{
    public class CropListing
    {
        public int CropListingId { get; set; }

        public int FarmerId { get; set; }

        public string CropName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal PricePerKg { get; set; }

        public string Location { get; set; } = string.Empty;

        public DateTime HarvestDate { get; set; }

        public string Status { get; set; } = "Available";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
