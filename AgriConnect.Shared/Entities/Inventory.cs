namespace AgriConnect.Shared.Entities;

public class Inventory
{
    public int InventoryId { get; set; }
    public int SupplierId { get; set; }
    public string ItemName { get; set; } = string.Empty;
    public int QuantityInStock { get; set; }
    public string Unit { get; set; } = "unit";
    public decimal UnitPrice { get; set; }
    public string Status { get; set; } = "Available";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public Supplier? Supplier { get; set; }
}
