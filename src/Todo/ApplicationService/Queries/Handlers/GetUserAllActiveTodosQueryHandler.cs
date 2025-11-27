using Todo.ApplicationService.Queries.Contracts;
using Todo.Domain.Todo.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Queries.Handlers;

public class GetUserAllActiveTodosQueryHandler(ITodoRepository todoRepository)
    : IQueryHandler<GetUserAllActiveTodosQuery, List<Domain.Todo.Todo>>
{
    public async Task<List<Domain.Todo.Todo>> Handle(GetUserAllActiveTodosQuery request,
        CancellationToken cancellationToken)
    {
        return await todoRepository.GetUserAllActiveTodosAsync(request.UserId, cancellationToken);
    }
}