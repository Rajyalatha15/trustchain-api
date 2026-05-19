using Microsoft.EntityFrameworkCore;
using TrustChain.API.Data;
using TrustChain.API.Models;

namespace TrustChain.API.Repositories;

public class CredentialRepository : GenericRepository<WorkerCredential>, ICredentialRepository
{
    public CredentialRepository(TrustChainDbContext context) : base(context) { }

    public async Task<IEnumerable<WorkerCredential>> GetByWorkerIdAsync(int workerId) =>
        await _context.WorkerCredentials
            .Where(c => c.WorkerId == workerId)
            .Include(c => c.Platform)
            .OrderByDescending(c => c.IssuedAt)
            .ToListAsync();

    public async Task<WorkerCredential?> GetByWorkerAndPlatformAsync(int workerId, int platformId) =>
        await _context.WorkerCredentials
            .FirstOrDefaultAsync(c => c.WorkerId == workerId && c.PlatformId == platformId);
}