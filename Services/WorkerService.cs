using TrustChain.API.DTOs;
using TrustChain.API.Repositories;

namespace TrustChain.API.Services;

public class WorkerService : IWorkerService
{
    private readonly IWorkerRepository _workerRepo;
    private readonly IAuditLogRepository _auditRepo;

    public WorkerService(IWorkerRepository workerRepo, IAuditLogRepository auditRepo)
    {
        _workerRepo = workerRepo;
        _auditRepo = auditRepo;
    }

    public async Task<WorkerProfileDto> GetProfileAsync(int workerId)
    {
        var worker = await _workerRepo.GetByIdAsync(workerId)
            ?? throw new KeyNotFoundException("Worker not found.");

        return new WorkerProfileDto(
            worker.Id, worker.FullName, worker.Email,
            worker.PhoneNumber, worker.Role, worker.CreatedAt);
    }

    public async Task<WorkerProfileDto> UpdateProfileAsync(int workerId, UpdateProfileDto dto)
    {
        var worker = await _workerRepo.GetByIdAsync(workerId)
            ?? throw new KeyNotFoundException("Worker not found.");

        if (!string.IsNullOrWhiteSpace(dto.FullName)) worker.FullName = dto.FullName;
        if (!string.IsNullOrWhiteSpace(dto.PhoneNumber)) worker.PhoneNumber = dto.PhoneNumber;

        await _workerRepo.UpdateAsync(worker);
        return new WorkerProfileDto(
            worker.Id, worker.FullName, worker.Email,
            worker.PhoneNumber, worker.Role, worker.CreatedAt);
    }

    public async Task<IEnumerable<AuditLogResponseDto>> GetAuditLogsAsync(int workerId)
    {
        var logs = await _auditRepo.GetByWorkerIdAsync(workerId);
        return logs.Select(l => new AuditLogResponseDto(
            l.Id, l.Action, l.Details, l.Timestamp, l.IpAddress));
    }
}