namespace AgriConnect.Shared.Entities;

public class Delivery
{
    public int DeliveryId { get; set; }
    public int OrderId { get; set; }
    public string Status { get; set; } = "Pending";
    public string TrackingNumber { get; set; } = string.Empty;
    public string DeliveryAddress { get; set; } = string.Empty;
    public DateTime? EstimatedDeliveryDate { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Order? Order { get; set; }
}
