using CommonTestUtilities.Requests;
using FluentAssertions;
using TaskManager.Application.UseCases.Tasks.Update;
using TaskManager.Exceptions.ExceptionBase;

namespace Validators.Tests.Tasks.Update;

public class UpdateTaskValidatorTests
{
    [Fact]
    public void Success()
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Error_Title_Empty(string title)
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Title = title;

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.TITLE_IS_REQUIRED));
    }

    [Fact]
    public void Success_Title_Null()
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Title = null;

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Error_Description_TooLong()
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Description = new string('a', 501);

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.DESCRIPTION_TOO_LONG));
    }

    [Fact]
    public void Success_Description_Null()
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Description = null;

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Success_Description_ExactlyMaxLength()
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Description = new string('a', 500);

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Theory]
    [InlineData("INVALID")]
    [InlineData("pending123")]
    [InlineData("finished")]
    [InlineData("123")]
    public void Error_Status_Invalid(string status)
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Status = status;

        var result = validator.Validate(request);

        result.IsValid.Should().BeFalse();
        result.Errors.Should().ContainSingle()
            .And.Contain(e => e.ErrorMessage.Equals(ResourceErrorMessages.INVALID_STATUS_TRANSITION));
    }

    [Theory]
    [InlineData("PENDING")]
    [InlineData("IN_PROGRESS")]
    [InlineData("DONE")]
    public void Success_Status_Valid(string status)
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Status = status;

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }

    [Fact]
    public void Success_Status_Null()
    {
        var validator = new UpdateTaskValidator();
        var request = RequestUpdateTaskJsonBuilder.Build();
        request.Status = null;

        var result = validator.Validate(request);

        result.IsValid.Should().BeTrue();
    }
}