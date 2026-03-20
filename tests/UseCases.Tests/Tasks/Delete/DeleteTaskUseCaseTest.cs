using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.Tasks;
using FluentAssertions;
using TaskManager.Application.UseCases.Tasks.Delete;
using TaskManager.Exceptions.ExceptionBase;

namespace UseCases.Tests.Tasks.Delete;

public class DeleteTaskUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var repository = TasksWriteOnlyRepositoryBuilder.Build(deleteResult: true);
        var unitOfWork = UnitOfWorkBuilder.Build();

        var useCase = new DeleteTaskUseCase(repository.Object, unitOfWork.Object);

        var act = async () => await useCase.Execute(Guid.NewGuid().ToString());

        await act.Should().NotThrowAsync();
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-guid")]
    [InlineData("123abc")]
    public async Task Error_InvalidGuid(string invalidId)
    {
        var repository = TasksWriteOnlyRepositoryBuilder.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();

        var useCase = new DeleteTaskUseCase(repository.Object, unitOfWork.Object);

        var act = async () => await useCase.Execute(invalidId);

        await act.Should().ThrowAsync<NotFoundException>()
            .Where(e => e.Message.Equals(ResourceErrorMessages.TASK_NOT_FOUND));
    }

    [Fact]
    public async Task Error_TaskNotFound()
    {
        var repository = TasksWriteOnlyRepositoryBuilder.Build(deleteResult: false);
        var unitOfWork = UnitOfWorkBuilder.Build();

        var useCase = new DeleteTaskUseCase(repository.Object, unitOfWork.Object);

        var act = async () => await useCase.Execute(Guid.NewGuid().ToString());

        await act.Should().ThrowAsync<NotFoundException>()
            .Where(e => e.Message.Equals(ResourceErrorMessages.TASK_NOT_FOUND));
    }
}