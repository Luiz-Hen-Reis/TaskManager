using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories.Tasks;
using FluentAssertions;
using TaskManager.Application.UseCases.Tasks.GetAllPaged;

namespace UseCases.Tests.Tasks.GetAllPaged;

public class GetAllTasksPagedUseCaseTest
{
    [Fact]
    public async Task Success_WithoutFilter()
    {
        var repository = TasksReadOnlyRepositoryBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new GetAllTasksPagedUseCase(repository.Object, mapper);

        var result = await useCase.Execute(1, 10, null);

        result.Should().NotBeNull();
        result.Tasks.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Success_WithStatusFilter()
    {
        var repository = TasksReadOnlyRepositoryBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new GetAllTasksPagedUseCase(repository.Object, mapper);

        var result = await useCase.Execute(1, 10, "PENDING");

        result.Should().NotBeNull();
        result.Tasks.Should().NotBeEmpty();
    }

    [Fact]
    public async Task Success_ReturnsEmptyList_WhenNoTasksExist()
    {
        var repository = TasksReadOnlyRepositoryBuilder.Build([]);
        var mapper = MapperBuilder.Build();

        var useCase = new GetAllTasksPagedUseCase(repository.Object, mapper);

        var result = await useCase.Execute(1, 10, null);

        result.Should().NotBeNull();
        result.Tasks.Should().BeEmpty();
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("invalid_status")]
    [InlineData("123")]
    public async Task Success_IgnoresFilter_WhenStatusIsInvalid(string invalidStatus)
    {
        var repository = TasksReadOnlyRepositoryBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new GetAllTasksPagedUseCase(repository.Object, mapper);

        var result = await useCase.Execute(1, 10, invalidStatus);

        result.Should().NotBeNull();
        result.Tasks.Should().NotBeEmpty();
    }
}