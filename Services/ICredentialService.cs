using TrustChain.API.DTOs;

namespace TrustChain.API.Services;

public interface ICredentialService
{
    Task<CredentialResponseDto> IssueCredentialAsync(int workerId, CreateCredentialDto dto);
    Task<CredentialResponseDto> UpdateCredentialAsync(int credentialId, int workerId, UpdateCredentialDto dto);
    Task<TrustScoreResponseDto> GetTrustScoreAsync(int workerId);
    Task<IEnumerable<CredentialResponseDto>> GetCredentialsByWorkerAsync(int workerId);
    Task DeleteCredentialAsync(int credentialId, int workerId);
}