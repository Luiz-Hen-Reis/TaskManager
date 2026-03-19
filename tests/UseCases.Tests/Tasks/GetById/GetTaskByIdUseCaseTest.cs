using CommonTestUtilities.Entities;
using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories.Tasks;
using FluentAssertions;
using Moq;
using TaskManager.Application.UseCases.Tasks.GetById;
using TaskManager.Exceptions.ExceptionBase;

namespace UseCases.Tests.Tasks.GetById;

public class GetTaskByIdUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var task = TaskItemFactory.Build(1).First();
        var repository = TasksReadOnlyRepositoryBuilder.Build([task]);
        var mapper = MapperBuilder.Build();

        var useCase = new GetTaskByIdUseCase(repository.Object, mapper);

        var result = await useCase.Execute(task.Id.ToString());

        result.Should().NotBeNull();
        result.Id.Should().Be(task.Id);
        result.Title.Should().Be(task.Title);
    }

    [Theory]
    [InlineData("")]
    [InlineData("invalid-guid")]
    [InlineData("123")]
    public async Task Error_InvalidGuid(string invalidId)
    {
        var repository = TasksReadOnlyRepositoryBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new GetTaskByIdUseCase(repository.Object, mapper);

        var act = async () => await useCase.Execute(invalidId);

        await act.Should().ThrowAsync<NotFoundException>()
            .Where(e => e.Message.Equals(ResourceErrorMessages.TASK_NOT_FOUND));
    }

    [Fact]
    public async Task Error_TaskNotFound()
    {
        var repository = TasksReadOnlyRepositoryBuilder.Build([]);
        var mapper = MapperBuilder.Build();

        // repositório retorna null para qualquer Guid
        repository.Setup(r => r.GetById(It.IsAny<Guid>()))
            .ReturnsAsync((TaskManager.Domain.Entities.TaskItem?)null);

        var useCase = new GetTaskByIdUseCase(repository.Object, mapper);

        var act = async () => await useCase.Execute(Guid.NewGuid().ToString());

        await act.Should().ThrowAsync<NotFoundException>()
            .Where(e => e.Message.Equals(ResourceErrorMessages.TASK_NOT_FOUND));
    }
}