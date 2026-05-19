namespace TrustChain.API.DTOs;

public record AuditLogResponseDto(
    int Id,
    string Action,
    string Details,
    DateTime Timestamp,
    string IpAddress
);