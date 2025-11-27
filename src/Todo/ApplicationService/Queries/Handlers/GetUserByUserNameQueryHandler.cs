using Todo.ApplicationService.Queries.Contracts;
using Todo.Domain.User;
using Todo.Domain.User.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Queries.Handlers;

public class GetUserByUserNameQueryHandler(IUserRepository userRepository) : IQueryHandler<GetUserByUserNameQuery, User>
{
    public async Task<User> Handle(GetUserByUserNameQuery request, CancellationToken cancellationToken)
    {
        return await userRepository.GetByUsernameAsync(request.Username, cancellationToken);
    }
}