using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Repositories.Tasks;

namespace TaskManager.Infra.DataAccess.Repositories;

internal class TasksRepository : ITasksReadOnlyRepository, ITasksWriteOnlyRepository, ITasksUpdateOnlyRepository
{
    private readonly TaskManagerDbContext _dbContext;

    public TasksRepository(TaskManagerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task Add(TaskItem task)
    {
        _dbContext.Tasks.Add(task);
    }

    public async Task<List<TaskItem>> GetAllPaged(int page = 1, int pageSize = 10, TaskItemStatus? status = null)
    {
        var query = _dbContext.Tasks.AsNoTracking();

        if (status.HasValue)
        {
            query = query.Where(t => t.Status == status.Value);
        }

        return await query
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

     async Task<TaskItem?> ITasksReadOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Tasks.AsNoTracking().SingleOrDefaultAsync(task => task.Id == id);
    }

     async Task<TaskItem?> ITasksUpdateOnlyRepository.GetById(Guid id)
    {
        return await _dbContext.Tasks.SingleOrDefaultAsync(task => task.Id == id);
    }

    public void Update(TaskItem task)
    {
        _dbContext.Tasks.Update(task);
    }

    public async Task<bool> Delete(Guid id)
    {
        var result = await _dbContext.Tasks.FirstOrDefaultAsync(task => task.Id == id);

        if (result is null)
        {
            return false;
        }

        _dbContext.Tasks.Remove(result);

        return true;
    }
}
