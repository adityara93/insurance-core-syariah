using TSolution.Application.DTOs;
using TSolution.Application.Interfaces;
using TSolution.Domain.Entities;
using TSolution.Infrastructure.Repositories;

namespace Insurance.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly IRepository<Customer> _repo;

    public CustomerService(IRepository<Customer> repo)
    {
        _repo = repo;
    }

    public async Task<IEnumerable<CustomerDto>> GetAllAsync()
    {
        var data = await _repo.GetAllAsync();

        return data.Select(x => new CustomerDto
        {
            Id = x.Id,
            CustomerNo = x.CustomerNo,
            FullName = x.FullName,
            Phone = x.Phone,
            Email = x.Email
        });
    }

    public async Task<CustomerDto?> GetByIdAsync(long id)
    {
        var x = await _repo.GetByIdAsync(id);

        if (x == null) return null;

        return new CustomerDto
        {
            Id = x.Id,
            CustomerNo = x.CustomerNo,
            FullName = x.FullName,
            Phone = x.Phone,
            Email = x.Email
        };
    }

    public async Task<long> CreateAsync(CustomerDto dto)
    {
        var entity = new Customer
        {
            CustomerNo = dto.CustomerNo,
            FullName = dto.FullName,
            Phone = dto.Phone,
            Email = dto.Email
        };

        await _repo.AddAsync(entity);
        await _repo.SaveChangesAsync();

        return entity.Id;
    }
}