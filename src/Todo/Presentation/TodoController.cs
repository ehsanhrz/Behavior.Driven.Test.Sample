using MediatR;
using Microsoft.AspNetCore.Mvc;
using Todo.ApplicationService.Commands.Contracts;
using Todo.Presentation.Utils;
using Todo.SharedKernel.ApplicationService;

namespace Todo.Presentation;

[ApiController]
[Route("[controller]/[action]")]
public class TodoController(IMediator mediator) : BaseController
{
    [HttpPost(Name = "CreateTodo")]
    public async Task<ActionResult<CommandResponse>> CreateTodo([FromBody] CreateTodoCommand command)
    {
        return MapResponseToActionResult(await mediator.Send(command));
    }
    
    [HttpPost(Name = "ChangeTodoStatus")]
    public async Task<ActionResult<CommandResponse>> ChangeTodoStatus([FromBody] ChangeTodoStatusCommand command)
    {
        return MapResponseToActionResult(await mediator.Send(command));
    }
    
    [HttpPost(Name = "ChangeTodoRequiredTime")]
    public async Task<ActionResult<CommandResponse>> ChangeTodoRequiredTime([FromBody] ChangeTodoRequiredTimeCommand command)
    {
        return MapResponseToActionResult(await mediator.Send(command));
    }
}