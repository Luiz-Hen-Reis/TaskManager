using AutoMapper;
using TaskManager.Application.Extensions;
using TaskManager.Communication.Responses;
using TaskManager.Domain.Repositories.Tasks;
using TaskManager.Exceptions.ExceptionBase;

namespace TaskManager.Application.UseCases.Tasks.GetById;

public class GetTaskByIdUseCase : IGetTaskByIdUseCase
{
    private readonly ITasksReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetTaskByIdUseCase(ITasksReadOnlyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseTaskJson> Execute(string id)
    {
        var taskId = id.ToGuidOrNotFoundException();

        var result = await _repository.GetById(taskId);

        if (result is null)
        {
            throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        }

        return _mapper.Map<ResponseTaskJson>(result);
    }
}
