
namespace TaskManager.Domain.Repositories;

public interface IUnitOfWork
{
    Task Commit();
}
