using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.User;
using Todo.Domain.User.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Handlers;

public class CreateUserCommandHandler(IUserRepository userRepository)
    : INonTransactionalCommandHandler<CreateUserCommand>
{
    public async Task<CommandResponse> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        var user = new User(request.Username, request.Email, request.TimeCapacity);
        
        await userRepository.CreateAsync(user, cancellationToken);
        
        return new CommandResponse(CommandResponseType.Success);
    }
}