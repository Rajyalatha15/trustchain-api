using Microsoft.AspNetCore.Mvc;
using TrustChain.API.Data;
using TrustChain.API.DTOs;
using TrustChain.API.Models;
using Microsoft.EntityFrameworkCore;

namespace TrustChain.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PlatformController : ControllerBase
{
    private readonly TrustChainDbContext _context;

    public PlatformController(TrustChainDbContext context)
    {
        _context = context;
    }

    // GET api/platform
    [HttpGet]
    public async Task<IActionResult> GetPlatforms()
    {
        var platforms = await _context.Platforms
            .Where(p => p.IsActive)
            .Select(p => new PlatformResponseDto(p.Id, p.Name, p.Description, p.IsActive, p.CreatedAt))
            .ToListAsync();
        return Ok(ApiResponse<IEnumerable<PlatformResponseDto>>.Ok(platforms));
    }
}