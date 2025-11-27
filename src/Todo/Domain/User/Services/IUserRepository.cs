namespace Todo.Domain.User.Services;

public interface IUserRepository
{
    public Task CreateAsync(User user, CancellationToken cancellationToken = default);
    
    public Task<User> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    public Task<User> GetByUsernameAsync(string username, CancellationToken cancellationToken = default);

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default);
}
