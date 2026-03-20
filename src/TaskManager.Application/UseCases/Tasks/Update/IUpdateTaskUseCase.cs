using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Tasks.Update;

public interface IUpdateTaskUseCase
{
    Task Execute(string id, RequestUpdateTaskJson request);
}
