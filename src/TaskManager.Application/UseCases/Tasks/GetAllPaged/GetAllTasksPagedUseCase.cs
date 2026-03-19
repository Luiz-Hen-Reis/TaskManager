using AutoMapper;
using TaskManager.Communication.Responses;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Repositories.Tasks;

namespace TaskManager.Application.UseCases.Tasks.GetAllPaged;

public class GetAllTasksPagedUseCase : IGetAllTasksPagedUseCase
{
    private readonly ITasksReadOnlyRepository _repository;
    private readonly IMapper _mapper;

    public GetAllTasksPagedUseCase(ITasksReadOnlyRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<ResponseTasksJson> Execute(int page, int limit, string? status = null)
    {
        TaskItemStatus? mappedStatus = null;

        if (!string.IsNullOrEmpty(status) && Enum.TryParse<TaskItemStatusFilter>(status, ignoreCase: true, out var parsed))
            mappedStatus = (TaskItemStatus)parsed;

        var tasks = await _repository.GetAllPaged(page, limit, mappedStatus);

        return new ResponseTasksJson
        {
            Tasks = _mapper.Map<List<ResponseShortTaskJson>>(tasks)
        };
    }
}