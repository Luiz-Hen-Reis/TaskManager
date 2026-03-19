using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManager.Domain.Repositories;
using TaskManager.Domain.Repositories.Tasks;
using TaskManager.Infra.DataAccess;
using TaskManager.Infra.DataAccess.Repositories;

namespace TaskManager.Infra;

public static class DependencyInjectionExtension
{
    public static void AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        AddDbContext(services, configuration);
        AddRepositories(services);
    }

    public static void AddRepositories(IServiceCollection services)
    {
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ITasksReadOnlyRepository, TasksRepository>();
        services.AddScoped<ITasksWriteOnlyRepository, TasksRepository>();
        services.AddScoped<ITasksUpdateOnlyRepository, TasksRepository>();
    }

    public static void AddDbContext(IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Connection");

        var serverVersion = ServerVersion.AutoDetect(connectionString);

        services.AddDbContext<TaskManagerDbContext>(config => config.UseMySql(connectionString, serverVersion));
    }
}
