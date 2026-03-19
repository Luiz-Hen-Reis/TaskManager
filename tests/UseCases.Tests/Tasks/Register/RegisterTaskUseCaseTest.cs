using CommonTestUtilities.Mapper;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Repositories.Tasks;
using CommonTestUtilities.Requests;
using FluentAssertions;
using TaskManager.Application.UseCases.Tasks.Register;
using TaskManager.Exceptions.ExceptionBase;

namespace UseCases.Tests.Tasks.Register;

public class RegisterTaskUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        var repository = TasksWriteOnlyRepositoryBuilder.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new RegisterTaskUseCase(repository.Object, unitOfWork.Object, mapper);

        var request = RequestRegisterTaskJsonBuilder.Build();

        var result = await useCase.Execute(request);

        result.Should().NotBeNull();
        result.Id.Should().NotBeEmpty();
        result.Title.Should().Be(request.Title);
        result.Description.Should().Be(request.Description);
        result.Status.Should().Be("PENDING");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public async Task Error_Title_Empty(string title)
    {
        var repository = TasksWriteOnlyRepositoryBuilder.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new RegisterTaskUseCase(repository.Object, unitOfWork.Object, mapper);

        var request = RequestRegisterTaskJsonBuilder.Build();
        request.Title = title;

        var act = async () => await useCase.Execute(request);

        await act.Should().ThrowAsync<ErrorOnValidationException>()
            .Where(e => e.GetErrors().Contains(ResourceErrorMessages.TITLE_IS_REQUIRED));
    }

    [Fact]
    public async Task Error_Description_TooLong()
    {
        var repository = TasksWriteOnlyRepositoryBuilder.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();
        var mapper = MapperBuilder.Build();

        var useCase = new RegisterTaskUseCase(repository.Object, unitOfWork.Object, mapper);

        var request = RequestRegisterTaskJsonBuilder.Build();
        request.Description = new string('a', 501);

        var act = async () => await useCase.Execute(request);

        await act.Should().ThrowAsync<ErrorOnValidationException>()
            .Where(e => e.GetErrors().Contains(ResourceErrorMessages.DESCRIPTION_TOO_LONG));
    }
}