using TaskManager.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace TaskManager.Infra.DataAccess;

public class TaskManagerDbContext : DbContext
{
    public TaskManagerDbContext(DbContextOptions options) : base(options) { }
    
    public DbSet<TaskItem> Tasks { get; set; }
}
