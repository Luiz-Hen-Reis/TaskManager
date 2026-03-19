using CommonTestUtilities.Requests;
using FluentAssertions;
using TaskManager.Application.UseCases.Tasks.Register;
using TaskManager.Exceptions.ExceptionBase;

namespace Validators.Tests.Tasks.Register;

public class RegisterTaskValidatorTests
{
    [Fact]
    public void Success()
    {
        var validator = new RegisterTaskValidator();
        var request = RequestRegisterTaskJsonBuilder.Build();

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Error_Title_Empty(string title)
    {
        var validator = new RegisterTaskValidator();
        var request = RequestRegisterTaskJsonBuilder.Build();
        request.Title = title;

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.TITLE_IS_REQUIRED));
    }

    [Fact]
    public void Error_Description_TooLong()
    {
        var validator = new RegisterTaskValidator();
        var request = RequestRegisterTaskJsonBuilder.Build();
        request.Description = new string('a', 501);

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.DESCRIPTION_TOO_LONG));
    }

    [Fact]
    public void Success_Description_Null()
    {
        var validator = new RegisterTaskValidator();
        var request = RequestRegisterTaskJsonBuilder.Build();
        request.Description = null;

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Success_Description_ExactlyMaxLength()
    {
        var validator = new RegisterTaskValidator();
        var request = RequestRegisterTaskJsonBuilder.Build();
        request.Description = new string('a', 500);

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}