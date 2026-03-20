using AutoMapper;
using TaskManager.Communication.Requests;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Repositories;
using TaskManager.Domain.Repositories.Tasks;
using TaskManager.Exceptions.ExceptionBase;

namespace TaskManager.Application.UseCases.Tasks.Update;

public class UpdateTaskUseCase : IUpdateTaskUseCase
{
    private readonly IMapper _mapper;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ITasksUpdateOnlyRepository _repository;

    public UpdateTaskUseCase(IMapper mapper, IUnitOfWork unitOfWork, ITasksUpdateOnlyRepository repository)
    {
        _mapper = mapper;
        _unitOfWork = unitOfWork;
        _repository = repository;
    }

    public async Task Execute(string id, RequestUpdateTaskJson request)
    {
        Validate(request);

        if (!Guid.TryParse(id, out var taskId))
        {
            throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        }

        var task = await _repository.GetById(taskId);

        if (task is null)
        {
            throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        }

        if (task.Status == TaskItemStatus.DONE)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.TASK_ALREADY_DONE]);
        }

        if (request.Status is not null)
        {
            var newStatus = Enum.Parse<TaskItemStatus>(request.Status, ignoreCase: true);
            ValidateStatusTransition(task.Status, newStatus);
            task.Status = newStatus;
        }

        _mapper.Map(request, task);


        task.UpdatedAt = DateTime.UtcNow;

        _repository.Update(task);
        await _unitOfWork.Commit();
    }

    private void ValidateStatusTransition(TaskItemStatus current, TaskItemStatus requested)
    {  
        if ((int)requested != (int)current + 1)
        {
            throw new ErrorOnValidationException([ResourceErrorMessages.INVALID_STATUS_TRANSITION]);
        }
    }

    private void Validate(RequestUpdateTaskJson request)
    {
        var validator = new UpdateTaskValidator();
        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();
            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
