using Microsoft.EntityFrameworkCore;
using Todo.Domain.Todo.Enums;
using Todo.Domain.Todo.Services;
using Todo.SharedKernel.Infrastructure;

namespace Todo.Infrastructure.DomainServicesImplementation;

public class TodoRepository(DatabaseContext databaseContext) : ITodoRepository
{
    public async Task CreateAsync(Domain.Todo.Todo todo, CancellationToken cancellationToken = default)
    {
        await databaseContext.Todos.AddAsync(todo, cancellationToken);
    }

    public Task UpdateAsync(Domain.Todo.Todo todo, CancellationToken cancellationToken = default)
    {
        databaseContext.Attach(todo);

        databaseContext.Entry(todo).State = EntityState.Modified;

        return Task.CompletedTask;
    }

    public async Task<Domain.Todo.Todo> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await databaseContext.Todos.FindAsync([id], cancellationToken);
        if (result is null) throw new Exception("Todo Not found");

        return result;
    }

    public async Task<Domain.Todo.Todo> GetByTitleAndUserIdAsync(string title, int userId,
        CancellationToken cancellationToken = default)
    {
        var result =
            await databaseContext.Todos.FirstOrDefaultAsync(item => item.Title == title && item.UserId == userId,
                cancellationToken);
        
        if (result is null) throw new Exception("Todo Not found");

        return result;
    }

    public async Task<List<Domain.Todo.Todo>> GetUserAllTodosAsync(int userId,
        CancellationToken cancellationToken = default)
    {
        return await databaseContext.Todos.Where(item => item.UserId == userId).ToListAsync(cancellationToken);
    }

    public async Task<List<Domain.Todo.Todo>> GetUserAllActiveTodosAsync(int userId,
        CancellationToken cancellationToken = default)
    {
        return await databaseContext.Todos
            .Where(item =>
                item.UserId == userId && (item.Status == TodoStatus.Todo || item.Status == TodoStatus.InProgress))
            .ToListAsync(cancellationToken);
    }
}