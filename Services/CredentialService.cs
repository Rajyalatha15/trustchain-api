using TrustChain.API.Data;
using TrustChain.API.DTOs;
using TrustChain.API.Helpers;
using TrustChain.API.Models;
using TrustChain.API.Repositories;
using Microsoft.EntityFrameworkCore;

namespace TrustChain.API.Services;

public class CredentialService : ICredentialService
{
    private readonly ICredentialRepository _credRepo;
    private readonly IWorkerRepository _workerRepo;
    private readonly TrustChainDbContext _context;
    private readonly JwtHelper _jwtHelper;

    public CredentialService(
        ICredentialRepository credRepo,
        IWorkerRepository workerRepo,
        TrustChainDbContext context,
        JwtHelper jwtHelper)
    {
        _credRepo = credRepo;
        _workerRepo = workerRepo;
        _context = context;
        _jwtHelper = jwtHelper;
    }

    public async Task<CredentialResponseDto> IssueCredentialAsync(int workerId, CreateCredentialDto dto)
    {
        var platform = await _context.Platforms.FindAsync(dto.PlatformId)
            ?? throw new KeyNotFoundException("Platform not found.");

        var existing = await _credRepo.GetByWorkerAndPlatformAsync(workerId, dto.PlatformId);
        if (existing is not null)
            throw new InvalidOperationException($"Credential for {platform.Name} already exists. Use update instead.");

        var signature = _jwtHelper.GenerateDigitalSignature(workerId, dto.PlatformId, dto.DeliveryCount);

        var credential = new WorkerCredential
        {
            WorkerId = workerId,
            PlatformId = dto.PlatformId,
            DeliveryCount = dto.DeliveryCount,
            Rating = dto.Rating,
            IsVerified = true,
            DigitalSignature = signature,
            ExpiresAt = DateTime.UtcNow.AddYears(1)
        };

        await _credRepo.AddAsync(credential);
        await RecalculateTrustScoreAsync(workerId);

        return await MapToDto(credential, platform.Name);
    }

    public async Task<CredentialResponseDto> UpdateCredentialAsync(int credentialId, int workerId, UpdateCredentialDto dto)
    {
        var credential = await _context.WorkerCredentials
            .Include(c => c.Platform)
            .FirstOrDefaultAsync(c => c.Id == credentialId && c.WorkerId == workerId)
            ?? throw new KeyNotFoundException("Credential not found.");

        if (dto.DeliveryCount.HasValue) credential.DeliveryCount = dto.DeliveryCount.Value;
        if (dto.Rating.HasValue) credential.Rating = dto.Rating.Value;
        credential.DigitalSignature = _jwtHelper.GenerateDigitalSignature(workerId, credential.PlatformId, credential.DeliveryCount);

        await _credRepo.UpdateAsync(credential);
        await RecalculateTrustScoreAsync(workerId);

        return await MapToDto(credential, credential.Platform.Name);
    }

    public async Task<TrustScoreResponseDto> GetTrustScoreAsync(int workerId)
    {
        var worker = await _workerRepo.GetWorkerWithCredentialsAsync(workerId)
            ?? throw new KeyNotFoundException("Worker not found.");

        var credentials = worker.Credentials.Select(c => MapToDto(c, c.Platform.Name).Result).ToList();
        var score = worker.TrustScore?.AggregateScore ?? 0;

        return new TrustScoreResponseDto(
            worker.Id,
            worker.FullName,
            worker.Email,
            score,
            TrustScoreHelper.GetGrade(score),
            worker.TrustScore?.LastCalculated ?? DateTime.UtcNow,
            credentials
        );
    }

    public async Task<IEnumerable<CredentialResponseDto>> GetCredentialsByWorkerAsync(int workerId)
    {
        var credentials = await _credRepo.GetByWorkerIdAsync(workerId);
        return credentials.Select(c => MapToDto(c, c.Platform.Name).Result);
    }

    public async Task DeleteCredentialAsync(int credentialId, int workerId)
    {
        var credential = await _context.WorkerCredentials
            .FirstOrDefaultAsync(c => c.Id == credentialId && c.WorkerId == workerId)
            ?? throw new KeyNotFoundException("Credential not found or access denied.");

        _context.WorkerCredentials.Remove(credential);
        await _context.SaveChangesAsync();
        await RecalculateTrustScoreAsync(workerId);
    }

    private async Task RecalculateTrustScoreAsync(int workerId)
    {
        var credentials = await _credRepo.GetByWorkerIdAsync(workerId);
        var score = TrustScoreHelper.Calculate(credentials);

        var existing = await _context.TrustScores.FirstOrDefaultAsync(t => t.WorkerId == workerId);
        if (existing is not null)
        {
            existing.AggregateScore = score;
            existing.LastCalculated = DateTime.UtcNow;
            _context.TrustScores.Update(existing);
        }
        else
        {
            _context.TrustScores.Add(new TrustScore
            {
                WorkerId = workerId,
                AggregateScore = score
            });
        }

        await _context.SaveChangesAsync();
    }

    private static Task<CredentialResponseDto> MapToDto(WorkerCredential c, string platformName) =>
        Task.FromResult(new CredentialResponseDto(
            c.Id, platformName, c.DeliveryCount, c.Rating,
            c.IsVerified, c.IssuedAt, c.ExpiresAt, c.DigitalSignature));
}