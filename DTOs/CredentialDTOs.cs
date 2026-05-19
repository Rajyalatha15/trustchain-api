using System.ComponentModel.DataAnnotations;

namespace TrustChain.API.DTOs;

public record CreateCredentialDto(
    [Required] int PlatformId,
    [Required][Range(0, 100000)] int DeliveryCount,
    [Required][Range(0.0, 5.0)] decimal Rating
);

public record UpdateCredentialDto(
    [Range(0, 100000)] int? DeliveryCount,
    [Range(0.0, 5.0)] decimal? Rating
);

public record CredentialResponseDto(
    int Id,
    string PlatformName,
    int DeliveryCount,
    decimal Rating,
    bool IsVerified,
    DateTime IssuedAt,
    DateTime? ExpiresAt,
    string DigitalSignature
);

public record TrustScoreResponseDto(
    int WorkerId,
    string WorkerName,
    string Email,
    decimal AggregateScore,
    string ScoreGrade,
    DateTime LastCalculated,
    List<CredentialResponseDto> Credentials
);