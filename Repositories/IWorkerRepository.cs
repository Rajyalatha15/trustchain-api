using TrustChain.API.Models;

namespace TrustChain.API.Repositories;

public interface IWorkerRepository : IRepository<Worker>
{
    Task<Worker?> GetByEmailAsync(string email);
    Task<Worker?> GetWorkerWithCredentialsAsync(int workerId);
    Task<IEnumerable<Worker>> GetAllWorkersWithScoresAsync();
}