using TSolution.Application.DTOs;
using TSolution.Application.Interfaces;
using TSolution.Domain.Enums;
using TSolution.Domain.Entities;
using TSolution.Infrastructure.Repositories;

namespace Insurance.Application.Services;

public class ClaimService : IClaimService
{
    private readonly IRepository<Claim> _repo;

    public ClaimService(IRepository<Claim> repo)
    {
        _repo = repo;
    }

    public async Task<long> SubmitClaimAsync(ClaimDto dto)
    {
        var claim = new Claim
        {
            ClaimNo = GenerateClaimNo(),
            PolicyId = dto.PolicyId,
            ClaimAmount = dto.ClaimAmount,
            Description = dto.Description,
            ClaimDate = DateTime.Now,
            Status = ClaimStatus.Submitted
        };

        await _repo.AddAsync(claim);
        await _repo.SaveChangesAsync();

        return claim.Id;
    }

    private string GenerateClaimNo()
    {
        return "CLM" + DateTime.Now.ToString("yyyyMMddHHmmss");
    }
}