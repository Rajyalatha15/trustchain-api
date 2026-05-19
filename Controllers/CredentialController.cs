using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TrustChain.API.DTOs;
using TrustChain.API.Models;
using TrustChain.API.Services;

namespace TrustChain.API.Controllers;

[ApiController]
[Route("api/credential")]
[Authorize]
public class CredentialController : ControllerBase
{
    private readonly ICredentialService _credentialService;

    public CredentialController(ICredentialService credentialService)
    {
        _credentialService = credentialService;
    }

    private int GetWorkerId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    // POST api/credential
    [HttpPost]
    public async Task<IActionResult> IssueCredential([FromBody] CreateCredentialDto dto)
    {
        var result = await _credentialService.IssueCredentialAsync(GetWorkerId(), dto);
        return CreatedAtAction(nameof(GetCredentials),
            ApiResponse<CredentialResponseDto>.Ok(result, "Credential issued successfully"));
    }

    // GET api/credential
    [HttpGet]
    public async Task<IActionResult> GetCredentials()
    {
        var result = await _credentialService.GetCredentialsByWorkerAsync(GetWorkerId());
        return Ok(ApiResponse<IEnumerable<CredentialResponseDto>>.Ok(result));
    }

    // GET api/credential/trust-score
    [HttpGet("trust-score")]
    public async Task<IActionResult> GetTrustScore()
    {
        var result = await _credentialService.GetTrustScoreAsync(GetWorkerId());
        return Ok(ApiResponse<TrustScoreResponseDto>.Ok(result));
    }

    // PUT api/credential/{id}
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateCredential(int id, [FromBody] UpdateCredentialDto dto)
    {
        var result = await _credentialService.UpdateCredentialAsync(id, GetWorkerId(), dto);
        return Ok(ApiResponse<CredentialResponseDto>.Ok(result, "Credential updated"));
    }

    // DELETE api/credential/{id}
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCredential(int id)
    {
        await _credentialService.DeleteCredentialAsync(id, GetWorkerId());
        return Ok(ApiResponse<string>.Ok("Deleted", "Credential removed successfully"));
    }
}