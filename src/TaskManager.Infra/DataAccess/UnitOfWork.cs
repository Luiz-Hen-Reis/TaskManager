using TaskManager.Domain.Repositories;

namespace TaskManager.Infra.DataAccess;

public class UnitOfWork : IUnitOfWork
{
    private readonly TaskManagerDbContext _dbContext;

    public UnitOfWork(TaskManagerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Commit() => await _dbContext.SaveChangesAsync();
}
