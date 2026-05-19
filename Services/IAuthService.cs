using TrustChain.API.DTOs;

namespace TrustChain.API.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterDto dto, string ipAddress);
    Task<AuthResponseDto> LoginAsync(LoginDto dto, string ipAddress);
    Task ChangePasswordAsync(int workerId, ChangePasswordDto dto);
}