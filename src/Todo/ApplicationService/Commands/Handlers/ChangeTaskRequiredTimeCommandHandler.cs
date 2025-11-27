using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.Todo.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Handlers;

public class ChangeTaskRequiredTimeCommandHandler(ITodoRepository todoRepository)
    : ITransactionalCommandHandler<ChangeTodoRequiredTimeCommand>
{
    public async Task<CommandResponse> Handle(ChangeTodoRequiredTimeCommand request, CancellationToken cancellationToken)
    {
        var task = await todoRepository.GetByIdAsync(request.TaskId, cancellationToken);
        
        task.ChangeRequiredTimeToComplete(request.NewRequiredTime);
        
        await todoRepository.UpdateAsync(task, cancellationToken);
        
        return new CommandResponse(CommandResponseType.Success);
    }
}