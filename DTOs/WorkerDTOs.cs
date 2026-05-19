namespace TrustChain.API.DTOs;

public record WorkerProfileDto(
    int Id,
    string FullName,
    string Email,
    string? PhoneNumber,
    string Role,
    DateTime CreatedAt
);

public record UpdateProfileDto(
    string? FullName,
    string? PhoneNumber
);