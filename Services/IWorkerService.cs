using TrustChain.API.DTOs;

namespace TrustChain.API.Services;

public interface IWorkerService
{
    Task<WorkerProfileDto> GetProfileAsync(int workerId);
    Task<WorkerProfileDto> UpdateProfileAsync(int workerId, UpdateProfileDto dto);
    Task<IEnumerable<AuditLogResponseDto>> GetAuditLogsAsync(int workerId);
}