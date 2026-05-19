using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrustChain.API.DTOs;
using TrustChain.API.Models;
using TrustChain.API.Services;

namespace TrustChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class WorkerController : ControllerBase
{
    private readonly IWorkerService _workerService;
    private readonly IAuthService _authService;

    public WorkerController(IWorkerService workerService, IAuthService authService)
    {
        _workerService = workerService;
        _authService = authService;
    }

    private int GetWorkerId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // GET api/worker/profile
    [HttpGet("profile")]
    public async Task<IActionResult> GetProfile()
    {
        var result = await _workerService.GetProfileAsync(GetWorkerId());
        return Ok(ApiResponse<WorkerProfileDto>.Ok(result));
    }

    // PUT api/worker/profile
    [HttpPut("profile")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileDto dto)
    {
        var result = await _workerService.UpdateProfileAsync(GetWorkerId(), dto);
        return Ok(ApiResponse<WorkerProfileDto>.Ok(result, "Profile updated"));
    }

    // GET api/worker/audit-logs
    [HttpGet("audit-logs")]
    public async Task<IActionResult> GetAuditLogs()
    {
        var result = await _workerService.GetAuditLogsAsync(GetWorkerId());
        return Ok(ApiResponse<IEnumerable<AuditLogResponseDto>>.Ok(result));
    }

    // PUT api/worker/change-password
    [HttpPut("change-password")]
    public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordDto dto)
    {
        await _authService.ChangePasswordAsync(GetWorkerId(), dto);
        return Ok(ApiResponse<string>.Ok("Password changed successfully"));
    }
}