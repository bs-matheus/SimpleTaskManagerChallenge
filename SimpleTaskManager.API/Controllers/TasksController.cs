using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using SimpleTaskManager.Application.Exceptions;
using SimpleTaskManager.Application.UseCases.Tasks.Create;
using SimpleTaskManager.Application.UseCases.Tasks.Delete;
using SimpleTaskManager.Application.UseCases.Tasks.GetAll;
using SimpleTaskManager.Application.UseCases.Tasks.GetById;
using SimpleTaskManager.Application.UseCases.Tasks.Update;
using SimpleTaskManager.Communication.Requests;
using SimpleTaskManager.Communication.Responses;
using SimpleTaskManager.Repository.Context;

namespace SimpleTaskManager.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TasksController : ControllerBase
{
    private readonly TaskRegisterDbContext _dbContext;

    public TasksController(TaskRegisterDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    [HttpPost]
    [ProducesResponseType(typeof(ResponseTaskRegisterJson), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> CreateAsync([FromBody] RequestCreateTaskRegisterJson request)
    {
        try
        {
            var useCase = new CreateTaskRegisterUseCase(_dbContext);
            var reponse = await useCase.ExecuteAsync(request);
            return Created(string.Empty, reponse);
        }
        catch (ValidationException ex)
        {
            return BadRequest(error: ex.Message);
        }
        catch (Exception)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }

    [HttpGet]
    [ProducesResponseType(typeof(ResponseAllTasksJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetAll()
    {
        try
        {
            var useCase = new GetAllTasksUseCase(_dbContext);
            var reponse = useCase.Execute();
            return Ok(reponse);
        }
        catch (NoTasksFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }
    
    [HttpGet]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseTaskRegisterJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult GetById([FromRoute] Guid id)
    {
        try
        {
            var useCase = new GetTaskByIdUseCase(_dbContext);
            var response = useCase.Execute(id);
            return Ok(response);
        }
        catch (NoTasksFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }
    
    [HttpPut]
    [Route("{id}")]
    [ProducesResponseType(typeof(ResponseTaskRegisterJson), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(string), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> UpdateAsync([FromRoute] Guid id, [FromBody] RequestUpdateTaskRegisterJson request)
    {
        try
        {
            var useCase = new UpdateTaskRegisterUseCase(_dbContext);
            var response = await useCase.ExecuteAsync(id, request);
            return Ok(response);
        }
        catch (NoTasksFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (ValidationException ex)
        {
            return BadRequest(error: ex.Message);
        }
        catch (Exception)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }
    
    [HttpDelete]
    [Route("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(typeof(string), StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public async Task<IActionResult> DeleteAsync([FromRoute] Guid id)
    {
        try
        {
            var useCase = new DeleteTaskRegisterUseCase(_dbContext);
            await useCase.ExecuteAsync(id);
            return NoContent();
        }
        catch (NoTasksFoundException ex)
        {
            return NotFound(ex.Message);
        }
        catch (Exception)
        {
            return Problem(statusCode: StatusCodes.Status500InternalServerError);
        }
    }
}
