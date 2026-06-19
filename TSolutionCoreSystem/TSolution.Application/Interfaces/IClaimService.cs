using TSolution.Application.DTOs;

namespace TSolution.Application.Interfaces;

public interface IClaimService
{
    Task<long> SubmitClaimAsync(ClaimDto dto);
}