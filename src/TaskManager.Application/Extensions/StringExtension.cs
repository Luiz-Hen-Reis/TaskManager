using TaskManager.Exceptions.ExceptionBase;

namespace TaskManager.Application.Extensions;

public static class StringExtension
{
    public static Guid ToGuidOrNotFoundException(this string id)
    {
        if (!Guid.TryParse(id, out var guid))
            throw new NotFoundException(ResourceErrorMessages.TASK_NOT_FOUND);

        return guid;
    }
}
