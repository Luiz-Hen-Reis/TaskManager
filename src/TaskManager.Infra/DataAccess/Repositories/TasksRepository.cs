using Microsoft.EntityFrameworkCore;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Repositories.Tasks;

namespace TaskManager.Infra.DataAccess.Repositories;

internal class TasksRepository : ITasksReadOnlyRepository, ITasksWriteOnlyRepository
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
            query = query.Where(t => t.Status == status);
        }

        return await query.Skip(page - 1).Take(pageSize).ToListAsync();
    }

    public async Task<TaskItem?> GetById(Guid id)
    {
        return await _dbContext.Tasks.AsNoTracking().SingleOrDefaultAsync(task => task.Id == id);
    }
}
