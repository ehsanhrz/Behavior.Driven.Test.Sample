using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.Todo.Services;
using Todo.Domain.User.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Handlers;

public class ChangeUserTimeCapacityCommandHandler(IUserRepository userRepository, ITodoRepository todoRepository)
    : ITransactionalCommandHandler<ChangeUserTimeCapacityCommand>
{
    public async Task<CommandResponse> Handle(ChangeUserTimeCapacityCommand request, CancellationToken cancellationToken)
    {
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        var activeTodos = await todoRepository.GetUserAllActiveTodosAsync(request.UserId, cancellationToken);

        user.ChangeTimeCapacity(request.NewTimeCapacity, activeTodos);

        await userRepository.UpdateAsync(user, cancellationToken);

        return new CommandResponse(CommandResponseType.Success);
    }
}
