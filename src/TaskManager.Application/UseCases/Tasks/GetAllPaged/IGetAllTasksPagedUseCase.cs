using TaskManager.Communication.Responses;
using TaskManager.Domain.Enums;

namespace TaskManager.Application.UseCases.Tasks.GetAllPaged;

public interface IGetAllTasksPagedUseCase
{
    Task<ResponseTasksJson> Execute(int page, int limit, string? filter);
}
