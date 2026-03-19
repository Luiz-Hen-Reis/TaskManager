using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Tasks.GetById;

public interface IGetTaskByIdUseCase
{
    Task<ResponseTaskJson> Execute(string id);
}
