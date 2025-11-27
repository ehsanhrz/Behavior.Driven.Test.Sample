using Microsoft.EntityFrameworkCore;
using Todo.Domain.User;
using Todo.Domain.User.Services;
using Todo.SharedKernel.Infrastructure;

namespace Todo.Infrastructure.DomainServicesImplementation;

public class UserRepository(DatabaseContext databaseContext) : IUserRepository
{
    public async Task CreateAsync(User user, CancellationToken cancellationToken = default)
    {
        await databaseContext.Users.AddAsync(user, cancellationToken);
    }

    public async Task<User> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var result = await databaseContext.Users.FindAsync([id], cancellationToken);
        if (result == null) throw new Exception("User not found");
        
        return result;
    }

    public async Task<User> GetByUsernameAsync(string username, CancellationToken cancellationToken = default)
    {
        var result = await databaseContext.Users.SingleOrDefaultAsync(x => x.Username == username, cancellationToken);
        if (result == null) throw new Exception("User not found");
        
        return result;
    }

    public Task UpdateAsync(User user, CancellationToken cancellationToken = default)
    {
        databaseContext.Attach(user);
        databaseContext.Entry(user).State = EntityState.Modified;

        return Task.CompletedTask;
    }
}
