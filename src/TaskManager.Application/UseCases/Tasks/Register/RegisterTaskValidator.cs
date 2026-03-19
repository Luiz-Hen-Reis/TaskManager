using FluentValidation;
using TaskManager.Exceptions.ExceptionBase;
using TaskManager.Communication.Requests;

namespace TaskManager.Application.UseCases.Tasks.Register;

public class RegisterTaskValidator : AbstractValidator<RequestRegisterTaskJson>
{
    public RegisterTaskValidator()
    {
        RuleFor(task => task.Title).NotEmpty()
            .WithMessage(ResourceErrorMessages.TITLE_IS_REQUIRED);

        When(task => !string.IsNullOrEmpty(task.Description), () =>
        {
            RuleFor(task => task.Description)
                .MaximumLength(500)
                .WithMessage(ResourceErrorMessages.DESCRIPTION_TOO_LONG);
        });
    }
}
