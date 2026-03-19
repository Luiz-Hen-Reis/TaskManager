using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using TaskManager.Communication.Responses;
using TaskManager.Exceptions.ExceptionBase;

namespace TaskManager.API.Filters;

public class ExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
     {
        if (context.Exception is TaskManagerException)
        {
            HandleProjectException(context);
        } else
        {
            ThrowUnkownException(context);
        }
    }

    private void HandleProjectException(ExceptionContext context)
    {
        var taskManagerException = (TaskManagerException)context.Exception;
        var errorResponse = new ResponseErrorJson(taskManagerException.GetErrors());

        context.HttpContext.Response.StatusCode = taskManagerException.StatusCode;
        context.Result = new ObjectResult(errorResponse);
    }

    private void ThrowUnkownException(ExceptionContext context) 
    {
        var errorMessage = new ResponseErrorJson(ResourceErrorMessages.UNKNOWN_ERROR);

        context.HttpContext.Response.StatusCode = StatusCodes.Status500InternalServerError;
        context.Result = new ObjectResult(errorMessage);
    }
}
