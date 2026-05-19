using System.ComponentModel.DataAnnotations;

namespace TrustChain.API.DTOs;

public record RegisterDto(
    [Required][MaxLength(100)] string FullName,
    [Required][EmailAddress] string Email,
    [Required][MinLength(6)] string Password,
    string? PhoneNumber
);

public record LoginDto(
    [Required][EmailAddress] string Email,
    [Required] string Password
);

public record AuthResponseDto(
    string Token,
    string Email,
    string FullName,
    int WorkerId,
    string Role
);

public record ChangePasswordDto(
    [Required] string CurrentPassword,
    [Required][MinLength(6)] string NewPassword
);