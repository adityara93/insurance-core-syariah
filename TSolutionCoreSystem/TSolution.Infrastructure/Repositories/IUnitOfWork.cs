using TSolution.Infrastructure.Repositories;

namespace TSolution.Infrastructure.Repositories;

public interface IUnitOfWork
{
    IRepository<T> Repository<T>() where T : class;
    Task<int> SaveChangesAsync();
}