using AutoMapper;
using TaskManager.Application.Extensions;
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
        var taskId = id.ToGuidOrNotFoundException();

        var result = await _repository.Delete(taskId);

        if (result is false)
        {
            throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);
        }

        await _unitOfWork.Commit();
    }
}
