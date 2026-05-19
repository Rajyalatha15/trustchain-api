using System.ComponentModel.DataAnnotations;

namespace TrustChain.API.DTOs;

public record CreatePlatformDto(
    [Required][MaxLength(100)] string Name,
    string Description
);

public record PlatformResponseDto(
    int Id,
    string Name,
    string Description,
    bool IsActive,
    DateTime CreatedAt
);