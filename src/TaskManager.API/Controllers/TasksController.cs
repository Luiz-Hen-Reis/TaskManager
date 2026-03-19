using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.Tasks.GetAllPaged;
namespace TaskManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAllTasks(
        [FromServices] IGetAllTasksPagedUseCase useCase,
        [FromQuery] int page = 1,
        [FromQuery] int limit = 10,
        [FromQuery] string? status = null
    )
    {
        var response = await useCase.Execute(page, limit, status);

        if (response.Tasks.Count != 0)
        {
            return Ok(response);
        }

        return NoContent();
    }
    
}
