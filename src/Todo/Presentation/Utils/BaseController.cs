using System.Net;
using Microsoft.AspNetCore.Mvc;
using Todo.SharedKernel.ApplicationService;

namespace Todo.Presentation.Utils;

public abstract class BaseController : ControllerBase
{
    protected ActionResult<CommandResponse> MapResponseToActionResult(CommandResponse response)
    {
        return response.ResponseType switch
        {
            CommandResponseType.Success => Ok(response),
            CommandResponseType.Failure => BadRequest(response),
            _ => StatusCode((int)HttpStatusCode.InternalServerError, response)
        };
    }
}