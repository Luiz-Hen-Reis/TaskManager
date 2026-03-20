using FluentValidation;
using TaskManager.Communication.Requests;
using TaskManager.Domain.Enums;
using TaskManager.Exceptions.ExceptionBase;

namespace TaskManager.Application.UseCases.Tasks.Update;

public class UpdateTaskValidator : AbstractValidator<RequestUpdateTaskJson>
{
    public UpdateTaskValidator()
    {
        When(task => task.Title is not null, () =>
        {
            RuleFor(task => task.Title)
                .NotEmpty()
                .WithMessage(ResourceErrorMessages.TITLE_IS_REQUIRED);
        });

        When(task => !string.IsNullOrEmpty(task.Description), () =>
        {
            RuleFor(task => task.Description)
                .MaximumLength(500)
                .WithMessage(ResourceErrorMessages.DESCRIPTION_TOO_LONG);
        });

        When(task => !string.IsNullOrEmpty(task.Status), () =>
        {
            RuleFor(task => task.Status)
                .Must(status => Enum.TryParse<TaskItemStatus>(status, ignoreCase: true, out var parsed)
                                && !int.TryParse(status, out _))
                .WithMessage(ResourceErrorMessages.INVALID_STATUS_TRANSITION);
        });
    }
}
