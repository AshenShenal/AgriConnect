
using System;
using System.ComponentModel.DataAnnotations;

namespace FarmerService.DTOs
{
    public class CreateCropListingDto
    {
        [Range(1, int.MaxValue)]
        public int FarmerId { get; set; }

        [Required]
        public string CropName { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Quantity { get; set; }

        [Range(0.01, double.MaxValue)]
        public decimal PricePerKg { get; set; }

        [Required]
        public string Location { get; set; } = string.Empty;

        public DateTime HarvestDate { get; set; }
    }

    public class CropListingResponseDto
    {
        public int CropListingId { get; set; }

        public int FarmerId { get; set; }

        public string CropName { get; set; } = string.Empty;

        public decimal Quantity { get; set; }

        public decimal PricePerKg { get; set; }

        public string Location { get; set; } = string.Empty;

        public DateTime HarvestDate { get; set; }

        public string Status { get; set; } = string.Empty;

        public DateTime CreatedAt { get; set; }
    }
}
