using TaskManager.Domain.Entities;

namespace TaskManager.Domain.Repositories.Tasks;

public interface ITasksWriteOnlyRepository
{
    Task Add(TaskItem task);

    /// <summary>
    /// This function returns TRUE if the deletion was successful
    /// otherwise returns FALSE
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<bool> Delete(Guid id);
}
