using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;

namespace TaskManager.Application.UseCases.Tasks.Register;

public interface IRegisterTaskUseCase
{
    Task<ResponseTaskJson> Execute(RequestRegisterTaskJson request);
}
