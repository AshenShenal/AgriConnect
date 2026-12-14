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

    /// <summary>Supplier details included with a quotation response.</summary>
public sealed record QuotationSupplierDto(int SupplierId, string CompanyName);

/// <summary>A quotation with only the supplier details needed by API clients.</summary>
public sealed record QuotationResponseDto(
    int QuotationId,
    int SupplyRequestId,
    int SupplierId,
    decimal UnitPrice,
    int Quantity,
    decimal TotalAmount,
    string Notes,
    string Status,
    DateTime CreatedAt,
    QuotationSupplierDto? Supplier);

/// <summary>Delivery details included with a supplier order response.</summary>
public sealed record SupplierDeliveryDto(
    int DeliveryId,
    int OrderId,
    string Status,
    string TrackingNumber,
    string DeliveryAddress,
    DateTime? EstimatedDeliveryDate,
    DateTime? DeliveredAt,
    DateTime UpdatedAt);

/// <summary>An order and its delivery details without circular entity navigation.</summary>
public sealed record SupplierOrderResponseDto(
    int OrderId,
    int QuotationId,
    int FarmerId,
    int SupplierId,
    decimal TotalAmount,
    string Status,
    DateTime CreatedAt,
    SupplierDeliveryDto? Delivery);



public class CreateSupplyRequestDto
{
    [Range(1, int.MaxValue)] public int FarmerId { get; set; }
    [Required] public string ItemName { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    [Required] public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
}

public class CreateInventoryDto
{
    [Range(1, int.MaxValue)] public int SupplierId { get; set; }
    [Required] public string ItemName { get; set; } = string.Empty;
    [Range(1, int.MaxValue)] public int QuantityInStock { get; set; }
    [Required] public string Unit { get; set; } = "unit";
    [Range(typeof(decimal), "0.01", "999999999")] public decimal UnitPrice { get; set; }
}

public class CreateQuotationDto
{
    [Range(1, int.MaxValue)] public int SupplyRequestId { get; set; }
    [Range(1, int.MaxValue)] public int SupplierId { get; set; }
    [Range(typeof(decimal), "0.01", "999999999")] public decimal UnitPrice { get; set; }
    [Range(1, int.MaxValue)] public int Quantity { get; set; }
    public string Notes { get; set; } = string.Empty;
}

public class CreateOrderDto
{
    [Range(1, int.MaxValue)] public int QuotationId { get; set; }
    [Range(1, int.MaxValue)] public int FarmerId { get; set; }
}

public class UpdateDeliveryDto
{
    [Required] public string Status { get; set; } = string.Empty;
    public string TrackingNumber { get; set; } = string.Empty;
    public DateTime? EstimatedDeliveryDate { get; set; }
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