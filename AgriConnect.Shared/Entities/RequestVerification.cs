namespace AgriConnect.Shared.Entities;

public class RequestVerification
{
    public int RequestVerificationId { get; set; }
    public int SupplyRequestId { get; set; }
    public int OfficerId { get; set; }
    public string Status { get; set; } = "Pending";
    public string Remarks { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
