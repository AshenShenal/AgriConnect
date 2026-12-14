namespace AgriConnect.Shared.Entities;

public class Farmer
{
    public int FarmerId { get; set; }
    public int UserId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public User? User { get; set; }
    public ICollection<SupplyRequest> SupplyRequests { get; set; } = new List<SupplyRequest>();
    public ICollection<CropListing> CropListings { get; set; } = new List<CropListing>();
}
