namespace TrustChain.API.Models;

public class WorkerCredential
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public int PlatformId { get; set; }
    public int DeliveryCount { get; set; }
    public decimal Rating { get; set; }
    public bool IsVerified { get; set; } = false;
    public DateTime IssuedAt { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiresAt { get; set; }
    public string DigitalSignature { get; set; } = string.Empty;

    public Worker Worker { get; set; } = null!;
    public Platform Platform { get; set; } = null!;
}