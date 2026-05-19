using Microsoft.EntityFrameworkCore;
using TrustChain.API.Data;
using TrustChain.API.Models;

namespace TrustChain.API.Repositories;

public class AuditLogRepository : GenericRepository<AuditLog>, IAuditLogRepository
{
    public AuditLogRepository(TrustChainDbContext context) : base(context) { }

    public async Task<IEnumerable<AuditLog>> GetByWorkerIdAsync(int workerId, int take = 20) =>
        await _context.AuditLogs
            .Where(a => a.WorkerId == workerId)
            .OrderByDescending(a => a.Timestamp)
            .Take(take)
            .ToListAsync();

    public async Task LogAsync(int workerId, string action, string details, string ipAddress)
    {
        var log = new AuditLog
        {
            WorkerId = workerId,
            Action = action,
            Details = details,
            IpAddress = ipAddress,
            Timestamp = DateTime.UtcNow
        };
        await AddAsync(log);
    }
}