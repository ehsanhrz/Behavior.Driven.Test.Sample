using MediatR;
using Newtonsoft.Json;

namespace Todo.SharedKernel.ApplicationService;

public abstract class TransactionalCommand : Command
{
}

public abstract class NonTransactionalCommand : Command
{
}

public abstract class Command : IRequest<CommandResponse>
{
    [JsonIgnore]
    public DateTimeOffset CommandCreated { get; } = DateTimeOffset.UtcNow;
    
    [JsonIgnore]
    public Guid CommandId { get; } = Guid.NewGuid();
}
