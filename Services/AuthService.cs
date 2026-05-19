using TrustChain.API.DTOs;
using TrustChain.API.Helpers;
using TrustChain.API.Models;
using TrustChain.API.Repositories;

namespace TrustChain.API.Services;

public class AuthService : IAuthService
{
    private readonly IWorkerRepository _workerRepo;
    private readonly IAuditLogRepository _auditRepo;
    private readonly JwtHelper _jwtHelper;

    public AuthService(
        IWorkerRepository workerRepo,
        IAuditLogRepository auditRepo,
        JwtHelper jwtHelper)
    {
        _workerRepo = workerRepo;
        _auditRepo = auditRepo;
        _jwtHelper = jwtHelper;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string ipAddress)
    {
        if (await _workerRepo.ExistsAsync(w => w.Email == dto.Email.ToLower()))
            throw new InvalidOperationException("Email is already registered.");

        var worker = new Worker
        {
            FullName = dto.FullName,
            Email = dto.Email.ToLower(),
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
            PhoneNumber = dto.PhoneNumber,
            Role = "Worker"
        };

        await _workerRepo.AddAsync(worker);
        await _auditRepo.LogAsync(worker.Id, "REGISTER", "New worker registered", ipAddress);

        return new AuthResponseDto(
            _jwtHelper.GenerateToken(worker),
            worker.Email,
            worker.FullName,
            worker.Id,
            worker.Role
        );
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, string ipAddress)
    {
        var worker = await _workerRepo.GetByEmailAsync(dto.Email)
            ?? throw new UnauthorizedAccessException("Invalid email or password.");

        if (!BCrypt.Net.BCrypt.Verify(dto.Password, worker.PasswordHash))
            throw new UnauthorizedAccessException("Invalid email or password.");

        if (!worker.IsActive)
            throw new UnauthorizedAccessException("Account is deactivated.");

        await _auditRepo.LogAsync(worker.Id, "LOGIN", "Worker logged in", ipAddress);

        return new AuthResponseDto(
            _jwtHelper.GenerateToken(worker),
            worker.Email,
            worker.FullName,
            worker.Id,
            worker.Role
        );
    }

    public async Task ChangePasswordAsync(int workerId, ChangePasswordDto dto)
    {
        var worker = await _workerRepo.GetByIdAsync(workerId)
            ?? throw new KeyNotFoundException("Worker not found.");

        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, worker.PasswordHash))
            throw new UnauthorizedAccessException("Current password is incorrect.");

        worker.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        await _workerRepo.UpdateAsync(worker);
    }
}