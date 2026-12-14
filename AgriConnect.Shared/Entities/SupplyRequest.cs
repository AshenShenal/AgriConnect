namespace AgriConnect.Shared.Entities;

public class SupplyRequest
{
    public int SupplyRequestId { get; set; }
    public int FarmerId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public string DeliveryLocation { get; set; } = string.Empty;
    public DateTime PreferredDate { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Farmer? Farmer { get; set; }
    public ICollection<Quotation> Quotations { get; set; } = new List<Quotation>();
}
