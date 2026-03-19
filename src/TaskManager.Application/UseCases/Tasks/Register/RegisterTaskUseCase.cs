using AutoMapper;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Repositories;
using TaskManager.Domain.Repositories.Tasks;
using TaskManager.Exceptions.ExceptionBase;

namespace TaskManager.Application.UseCases.Tasks.Register;

public class RegisterTaskUseCase : IRegisterTaskUseCase
{
    private readonly ITasksWriteOnlyRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;

    public RegisterTaskUseCase(ITasksWriteOnlyRepository repository,
        IUnitOfWork unitOfWork,
        IMapper mapper
        )
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
    }

    public async Task<ResponseTaskJson> Execute(RequestRegisterTaskJson request)
    {
        Validate(request);

        var entity = _mapper.Map<TaskItem>(request);

        await _repository.Add(entity);

        await _unitOfWork.Commit();

        return _mapper.Map<ResponseTaskJson>(entity);
    }

    private void Validate(RequestRegisterTaskJson request)
    {
        var validator = new RegisterTaskValidator();

        var result = validator.Validate(request);

        if (!result.IsValid)
        {
            var errorMessages = result.Errors.Select(f => f.ErrorMessage).ToList();

            throw new ErrorOnValidationException(errorMessages);
        }
    }
}
