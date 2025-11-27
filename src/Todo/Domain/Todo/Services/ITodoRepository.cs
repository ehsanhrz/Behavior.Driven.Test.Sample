namespace Todo.Domain.Todo.Services;

public interface ITodoRepository
{
    public Task CreateAsync(Todo todo, CancellationToken cancellationToken = default);

    public Task UpdateAsync(Todo todo, CancellationToken cancellationToken = default);

    public Task<Todo> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<Todo> GetByTitleAndUserIdAsync(string title, int userId, CancellationToken cancellationToken = default);

    public Task<List<Todo>> GetUserAllTodosAsync(int userId, CancellationToken cancellationToken = default);

    public Task<List<Todo>> GetUserAllActiveTodosAsync(int userId, CancellationToken cancellationToken = default);
}