using TrustChain.API.Models;

namespace TrustChain.API.Repositories;

public interface ICredentialRepository : IRepository<WorkerCredential>
{
    Task<IEnumerable<WorkerCredential>> GetByWorkerIdAsync(int workerId);
    Task<WorkerCredential?> GetByWorkerAndPlatformAsync(int workerId, int platformId);
}