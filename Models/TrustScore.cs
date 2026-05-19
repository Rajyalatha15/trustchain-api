namespace TrustChain.API.Models;

public class TrustScore
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public decimal AggregateScore { get; set; }
    public DateTime LastCalculated { get; set; } = DateTime.UtcNow;

    public Worker Worker { get; set; } = null!;
}