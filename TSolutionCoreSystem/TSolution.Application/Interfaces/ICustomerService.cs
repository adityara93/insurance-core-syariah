using TSolution.Application.DTOs;

namespace TSolution.Application.Interfaces;

public interface ICustomerService
{
    Task<IEnumerable<CustomerDto>> GetAllAsync();
    Task<CustomerDto?> GetByIdAsync(long id);
    Task<long> CreateAsync(CustomerDto dto);
}