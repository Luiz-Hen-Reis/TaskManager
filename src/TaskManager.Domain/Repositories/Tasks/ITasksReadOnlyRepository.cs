using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;

namespace TaskManager.Domain.Repositories.Tasks;

public interface ITasksReadOnlyRepository
{
    Task<List<TaskItem>> GetAllPaged(int page, int pageSize, TaskItemStatus? status);

    Task<TaskItem?> GetById(Guid id);
}
