namespace AgriConnect.Shared.Entities;

public class Quotation
{
    public int QuotationId { get; set; }
    public int SupplyRequestId { get; set; }
    public int SupplierId { get; set; }
    public decimal UnitPrice { get; set; }
    public int Quantity { get; set; }
    public decimal TotalAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string Status { get; set; } = "Submitted";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public SupplyRequest? SupplyRequest { get; set; }
    public Supplier? Supplier { get; set; }
}
