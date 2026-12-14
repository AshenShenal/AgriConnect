using System.ComponentModel.DataAnnotations;

namespace AgriConnect.Shared.DTOs;

/// <summary>Farmer details included with a supply request response.</summary>
public sealed record SupplyRequestFarmerDto(int FarmerId, string FullName);

/// <summary>A supply request and the farmer details needed by API clients.</summary>
public sealed record SupplyRequestResponseDto(
    int SupplyRequestId,
    int FarmerId,
    string ItemName,
    int Quantity,
    string DeliveryLocation,
    DateTime PreferredDate,
    string Status,
    DateTime CreatedAt,
    SupplyRequestFarmerDto? Farmer);

public class CreateSupplyRequestDto
{
    [Range(1, int.MaxValue)] public int FarmerId { get; set; }
    [Required] public string ItemName { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Required] public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
}

public class CreateOrderDto
{
    [Range(1, int.MaxValue)] public int QuotationId { get; set; }
    [Range(1, int.MaxValue)] public int FarmerId { get; set; }
}

public class CreateCropListingDto
{
    [Range(1, int.MaxValue)] public int FarmerId { get; set; }
    [Required] public string CropName { get; set; } = string.Empty;
    [Range(typeof(decimal), "0.01", "999999999")] public decimal Quantity { get; set; }
    [Range(typeof(decimal), "0.01", "999999999")] public decimal PricePerKg { get; set; }
    [Required] public string Location { get; set; } = string.Empty;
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

public class VerifyRequestDto
{
    [Range(1, int.MaxValue)] public int SupplyRequestId { get; set; }
    [Range(1, int.MaxValue)] public int OfficerId { get; set; }
    [Required] public string Status { get; set; } = string.Empty;
    public string Remarks { get; set; } = string.Empty;
}