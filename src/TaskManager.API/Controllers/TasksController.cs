using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.Tasks.GetAllPaged;
using TaskManager.Communication.Responses;
namespace TaskManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(ResponseTasksJson), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetAllTasks(
        [FromServices] IGetAllTasksPagedUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        [FromQuery] string? status = null
    )
    {
        var response = await useCase.Execute(page, limit, status);

        return Ok(response);
    }
    
}
