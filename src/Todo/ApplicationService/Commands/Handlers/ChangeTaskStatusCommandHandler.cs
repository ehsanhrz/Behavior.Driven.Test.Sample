using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.DomainEvent.Events;
using Todo.Domain.Todo.Services;
using Todo.Domain.User.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Handlers;

public class ChangeTaskStatusCommandHandler(ITodoRepository todoRepository, IUserRepository userRepository)
    : ITransactionalCommandHandler<ChangeTodoStatusCommand>
{
    public async Task<CommandResponse> Handle(ChangeTodoStatusCommand request, CancellationToken cancellationToken)
    {
        var task = await todoRepository.GetByIdAsync(request.TaskId, cancellationToken);
        task.ChangeStatus(request.NewStatus);

        await todoRepository.UpdateAsync(task, cancellationToken);

        var user = await userRepository.GetByIdAsync(task.UserId, cancellationToken);

        return new CommandResponse(CommandResponseType.Success,
            [new TodoStatusChangedEvent(task.Status, task.Title, user.Email)]);
    }
}