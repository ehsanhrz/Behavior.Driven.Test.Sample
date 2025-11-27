using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.Todo.Services;
using Todo.Domain.User.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Handlers;

public class CreateTodoCommandHandler(IUserRepository userRepository, ITodoRepository todoRepository)
    : ITransactionalCommandHandler<CreateTodoCommand>
{
    public async Task<CommandResponse> Handle(CreateTodoCommand request, CancellationToken cancellationToken)
    {
        var newTask = new Domain.Todo.Todo(request.Title, request.Description, request.TimeRequired, request.UserId);
        
        var user = await userRepository.GetByIdAsync(request.UserId, cancellationToken);
        var userActiveTasks = await todoRepository.GetUserAllActiveTodosAsync(request.UserId, cancellationToken);

        user.ValidateUserTimeCapacityForNewTask(userActiveTasks, newTask);

        await todoRepository.CreateAsync(newTask, cancellationToken);

        return new CommandResponse(CommandResponseType.Success);
    }
}