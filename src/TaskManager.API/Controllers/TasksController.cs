using Microsoft.AspNetCore.Mvc;
using TaskManager.Application.UseCases.Tasks.GetAllPaged;
using TaskManager.Application.UseCases.Tasks.GetById;
using TaskManager.Application.UseCases.Tasks.Register;
using TaskManager.Communication.Requests;
using TaskManager.Communication.Responses;
namespace TaskManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> RegisterTask([FromServices] IRegisterTaskUseCase useCase,
        [FromBody] RequestRegisterTaskJson request)
    {
        var response = await useCase.Execute(request);

        return Created(string.Empty, response);
    }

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

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ResponseTaskJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ResponseErrorJson), StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetTaskById(
        [FromServices] IGetTaskByIdUseCase useCase,
        [FromRoute] string id
     )
    {
        var response = await useCase.Execute(id);

        return Ok(response);
    }
    
}
