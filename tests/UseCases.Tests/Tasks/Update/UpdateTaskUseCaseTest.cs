using CommonTestUtilities.Entities;
using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.Tasks;
using CommonTestUtilities.Requests;
using FluentAssertions;
using TaskManager.Application.UseCases.Tasks.Update;
using TaskManager.Domain.Enums;
using TaskManager.Exceptions.ExceptionBase;

namespace UseCases.Tests.Tasks.Update;

public class UpdateTaskUseCaseTest
{
    [Fact]
    public async Task Success_UpdateTitleAndDescription()
    {
        var task = TaskItemFactory.Build(1).First();
        task.Status = TaskItemStatus.PENDING;

        var repository = TasksUpdateOnlyRepositoryBuilder.Build(task);
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();

        var act = async () => await useCase.Execute(task.Id.ToString(), request);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task Success_UpdateStatus_PendingToInProgress()
    {
        var task = TaskItemFactory.Build(1).First();
        task.Status = TaskItemStatus.PENDING;

        var repository = TasksUpdateOnlyRepositoryBuilder.Build(task);
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Status = "IN_PROGRESS";

        var act = async () => await useCase.Execute(task.Id.ToString(), request);

        await act.Should().NotThrowAsync();
    }

    [Fact]
    public async Task Success_UpdateStatus_InProgressToDone()
    {
        var task = TaskItemFactory.Build(1).First();
        task.Status = TaskItemStatus.IN_PROGRESS;

        var repository = TasksUpdateOnlyRepositoryBuilder.Build(task);
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Status = "DONE";

        var act = async () => await useCase.Execute(task.Id.ToString(), request);

        await act.Should().NotThrowAsync();
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-guid")]
    [InlineData("123")]
    public async Task Error_InvalidGuid(string invalidId)
    {
        var repository = TasksUpdateOnlyRepositoryBuilder.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();

        var act = async () => await useCase.Execute(invalidId, request);

        await act.Should().ThrowAsync<NotFoundException>()
            .Where(e => e.Message.Equals(ResourceErrorMessages.TASK_NOT_FOUND));
    }

    [Fact]
    public async Task Error_TaskNotFound()
    {
        var repository = TasksUpdateOnlyRepositoryBuilder.Build(null);
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();

        var act = async () => await useCase.Execute(Guid.NewGuid().ToString(), request);

        await act.Should().ThrowAsync<NotFoundException>()
            .Where(e => e.Message.Equals(ResourceErrorMessages.TASK_NOT_FOUND));
    }

    [Fact]
    public async Task Error_TaskAlreadyDone()
    {
        var task = TaskItemFactory.Build(1).First();
        task.Status = TaskItemStatus.DONE;

        var repository = TasksUpdateOnlyRepositoryBuilder.Build(task);
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();

        var act = async () => await useCase.Execute(task.Id.ToString(), request);

        await act.Should().ThrowAsync<ErrorOnValidationException>()
            .Where(e => e.GetErrors().Contains(ResourceErrorMessages.TASK_ALREADY_DONE));
    }

    [Theory]
    [InlineData(TaskItemStatus.PENDING, "DONE")]
    [InlineData(TaskItemStatus.IN_PROGRESS, "PENDING")]
    [InlineData(TaskItemStatus.DONE, "PENDING")]
    public async Task Error_InvalidStatusTransition(TaskItemStatus currentStatus, string requestedStatus)
    {
        var task = TaskItemFactory.Build(1).First();
        task.Status = currentStatus;

        var repository = TasksUpdateOnlyRepositoryBuilder.Build(task);
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Status = requestedStatus;

        var act = async () => await useCase.Execute(task.Id.ToString(), request);

        await act.Should().ThrowAsync<ErrorOnValidationException>();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public async Task Error_Title_Empty(string title)
    {
        var task = TaskItemFactory.Build(1).First();
        task.Status = TaskItemStatus.PENDING;

        var repository = TasksUpdateOnlyRepositoryBuilder.Build(task);
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new UpdateTaskUseCase(mapper, unitOfWork.Object, repository.Object);

        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Title = title;

        var act = async () => await useCase.Execute(task.Id.ToString(), request);

        await act.Should().ThrowAsync<ErrorOnValidationException>()
            .Where(e => e.GetErrors().Contains(ResourceErrorMessages.TITLE_IS_REQUIRED));
    }
}