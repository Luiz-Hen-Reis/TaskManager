
using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Repositories.Tasks;

public interface ITasksUpdateOnlyRepository
{
    Task<TaskItem?> GetById(Guid id);

    void Update(TaskItem task);
}
