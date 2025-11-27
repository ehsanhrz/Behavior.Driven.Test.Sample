using MediatR;
using Microsoft.AspNetCore.Mvc;
using Todo.ApplicationService.Commands.Contracts;
using Todo.ApplicationService.Queries.Contracts;
using Todo.Domain.User;
using Todo.Presentation.Utils;
using Todo.SharedKernel.ApplicationService;

namespace Todo.Presentation;

[ApiController]
[Route("[controller]/[action]")]
public class UserController(IMediator mediator) : BaseController
{
    [HttpPost(Name = "CreateUser")]
    public async Task<ActionResult<CommandResponse>> CreateUser([FromBody] CreateUserCommand command)
    {
        return MapResponseToActionResult(await mediator.Send(command));
    }
    
    [HttpGet(Name = "GetUserAllActiveTodos")]
    public async Task<ActionResult<List<Domain.Todo.Todo>>> GetUserAllActiveTodos([FromQuery] GetUserAllActiveTodosQuery query)
    {
        return Ok(await mediator.Send(query));
    }
    
    [HttpGet(Name = "GetUserAllTodos")]
    public async Task<ActionResult<List<Domain.Todo.Todo>>> GetUserAllTodos([FromQuery] GetUserAllTodosQuery query)
    {
        return Ok(await mediator.Send(query));
    }
    
    [HttpGet(Name = "GetUserByUserName")]
    public async Task<ActionResult<User>> GetUserByUserName([FromQuery] GetUserByUserNameQuery query)
    {
        return Ok(await mediator.Send(query));
    }

    [HttpPost(Name = "ChangeUserTimeCapacity")]
    public async Task<ActionResult<CommandResponse>> ChangeUserTimeCapacity(
        [FromBody] ChangeUserTimeCapacityCommand command)
    {
        return MapResponseToActionResult(await mediator.Send(command));
    }
}
