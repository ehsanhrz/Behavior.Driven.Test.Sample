using MediatR;
using Newtonsoft.Json;

namespace Todo.SharedKernel.ApplicationService;

public class CommandResponse
{
    public CommandResponse(CommandResponseType responseType, string? message = null)
    {
        ResponseType = responseType;
        ErrorMessage = message;
    }

    public CommandResponse(CommandResponseType responseType, IList<IEvent> events)
    {
        ResponseType = responseType;
        Events = events;
    }
    public CommandResponse()
    {
        
    }
    public CommandResponseType ResponseType { get; set; }
    
    public string? ErrorMessage { get; set; }
    
    [JsonIgnore]
    public IList<IEvent>? Events { get; set; }
};

public enum CommandResponseType
{
    Success,
    Failure,
    Error
}