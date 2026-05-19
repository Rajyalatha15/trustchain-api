using TrustChain.API.Models;

namespace TrustChain.API.Repositories;

public interface IAuditLogRepository : IRepository<AuditLog>
{
    Task<IEnumerable<AuditLog>> GetByWorkerIdAsync(int workerId, int take = 20);
    Task LogAsync(int workerId, string action, string details, string ipAddress);
}