using Todo.ApplicationService.Queries.Contracts;
using Todo.Domain.Todo.Services;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Queries.Handlers;

public class GetUserAllTasksQueryHandler(ITodoRepository todoRepository)
    : IQueryHandler<GetUserAllTodosQuery, List<Domain.Todo.Todo>>
{
    public async Task<List<Domain.Todo.Todo>> Handle(GetUserAllTodosQuery request, CancellationToken cancellationToken)
    {
        return await todoRepository.GetUserAllTodosAsync(request.UserId, cancellationToken);
    }
}