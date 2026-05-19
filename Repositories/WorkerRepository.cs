using Microsoft.EntityFrameworkCore;
using TrustChain.API.Data;
using TrustChain.API.Models;

namespace TrustChain.API.Repositories;

public class WorkerRepository : GenericRepository<Worker>, IWorkerRepository
{
    public WorkerRepository(TrustChainDbContext context) : base(context) { }

    public async Task<Worker?> GetByEmailAsync(string email) =>
        await _context.Workers
            .FirstOrDefaultAsync(w => w.Email == email.ToLower());

    public async Task<Worker?> GetWorkerWithCredentialsAsync(int workerId) =>
        await _context.Workers
            .Include(w => w.Credentials)
                .ThenInclude(c => c.Platform)
            .Include(w => w.TrustScore)
            .FirstOrDefaultAsync(w => w.Id == workerId);

    public async Task<IEnumerable<Worker>> GetAllWorkersWithScoresAsync() =>
        await _context.Workers
            .Include(w => w.TrustScore)
            .OrderByDescending(w => w.TrustScore!.AggregateScore)
            .ToListAsync();
}