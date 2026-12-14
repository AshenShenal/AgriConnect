namespace AgriConnect.Shared.Entities;

public class Order
{
    public int OrderId { get; set; }
    public int FarmerId { get; set; }
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int QuotationId { get; set; }
    public int SupplierId { get; set; }
    public Quotation? Quotation { get; set; }
    public Delivery? Delivery { get; set; }
    
}