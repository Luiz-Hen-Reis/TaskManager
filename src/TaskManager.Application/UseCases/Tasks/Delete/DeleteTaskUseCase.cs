using AutoMapper;
using TaskManager.Domain.Repositories;
using TaskManager.Domain.Repositories.Tasks;
using TaskManager.Exceptions.ExceptionBase;

namespace TaskManager.Application.UseCases.Tasks.Delete;

public class DeleteTaskUseCase : IDeleteTaskUseCase
{
    private readonly ITasksWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public DeleteTaskUseCase(ITasksWriteOnlyRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(string id)
    {
        if (!Guid.TryParse(id, out var taskId))
        {
            throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        }

        var result = await _repository.Delete(taskId);

        if (result is false)
        {
            throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        }

        await _unitOfWork.Commit();
    }
}
