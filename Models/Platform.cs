using System.ComponentModel.DataAnnotations;

namespace TrustChain.API.Models;

public class Platform
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;
    public string ApiKey { get; set; } = Guid.NewGuid().ToString();
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<WorkerCredential> Credentials { get; set; } = new List<WorkerCredential>();
}