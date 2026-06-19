using TSolution.Application.DTOs;

namespace TSolution.Application.Interfaces;

public interface IPolicyService
{
    Task<long> CreatePolicyAsync(PolicyDto dto);
}