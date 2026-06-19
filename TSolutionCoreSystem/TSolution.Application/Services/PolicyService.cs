using TSolution.Application.DTOs;
using TSolution.Application.Interfaces;
using TSolution.Domain.Entities;
using TSolution.Infrastructure.Repositories;

namespace Insurance.Application.Services;

public class PolicyService : IPolicyService
{
    private readonly IRepository<Policy> _repo;

    public PolicyService(IRepository<Policy> repo)
    {
        _repo = repo;
    }

    public async Task<long> CreatePolicyAsync(PolicyDto dto)
    {
        var policy = new Policy
        {
            PolicyNo = GeneratePolicyNo(),
            ProposalId = dto.ProposalId,
            ContributionAmount = dto.ContributionAmount,
            StartDate = DateTime.Now,
            EndDate = DateTime.Now.AddYears(1)
        };

        await _repo.AddAsync(policy);
        await _repo.SaveChangesAsync();

        return policy.Id;
    }

    private string GeneratePolicyNo()
    {
        return "POL" + DateTime.Now.ToString("yyyyMMddHHmmss");
    }
}