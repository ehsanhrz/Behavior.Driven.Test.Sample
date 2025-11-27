using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Todo.Domain.Todo.Services;
using Todo.Domain.User;
using Todo.Domain.User.Services;
using Todo.SharedKernel.ApplicationService;
using Todo.SharedKernel.Infrastructure;

namespace Integration.Application.Commands;

public abstract class BaseCommandsTests(CommandsTestSetup setup)
{
    protected async Task<CommandResponse> ExecuteCommandAsync<T>(T command) where T : Command
    {
        using var scope = setup.ServiceProvider.CreateScope();
        var mediator = scope.ServiceProvider.GetRequiredService<IMediator>();
        return await mediator.Send(command);
    }
    
    protected async Task VerifyUserInDatabaseAsync(string username, string email, int timeCapacity)
    {
        using var scope = setup.ServiceProvider.CreateScope();
        var userRepository = scope.ServiceProvider.GetService<IUserRepository>() ?? 
                             throw new NullReferenceException("User repository is null");

        var user = await userRepository.GetByUsernameAsync(username);

        Assert.NotNull(user);
        Assert.Equal(username, user.Username);
        Assert.Equal(email, user.Email);
        Assert.Equal(timeCapacity, user.TimeCapacity);
    }
    
    protected async Task VerifyTodoInDatabaseAsync(int userId, string title, string description, int timeRequired)
    {
        using var scope = setup.ServiceProvider.CreateScope();
        var todoRepository = scope.ServiceProvider.GetService<ITodoRepository>() ??
                             throw new NullReferenceException("Todo repository is null");

        var todo = await todoRepository.GetByTitleAndUserIdAsync(title, userId);

        Assert.NotNull(todo);
        Assert.Equal(title, todo.Title);
        Assert.Equal(description, todo.Description);
        Assert.Equal(timeRequired, todo.RequiredTimeToComplete);
    }

    protected async Task<IEnumerable<Todo.Domain.Todo.Todo>> GetTodosForUserAsync(int userId)
    {
        using var scope = setup.ServiceProvider.CreateScope();
        var todoRepository = scope.ServiceProvider.GetService<ITodoRepository>() ??
                             throw new NullReferenceException("Todo repository is null");

        return await todoRepository.GetUserAllActiveTodosAsync(userId, CancellationToken.None);
    }

    protected async Task<User> GetUserAsync(int userId)
    {
        using var scope = setup.ServiceProvider.CreateScope();
        var userRepository = scope.ServiceProvider.GetService<IUserRepository>() ??
                             throw new NullReferenceException("User repository is null");

        return await userRepository.GetByIdAsync(userId, CancellationToken.None);
    }
    
    protected (string username, string email, int timeCapacity) GenerateUserDetails()
    {
        var username = "test" + Guid.NewGuid();
        var email = "test" + Guid.NewGuid() + "@test.com";
        var timeCapacity = 10;
        
        return (username, email, timeCapacity);
    }
    
    protected async Task<User> CreateUserForTest(string username, string email, int timeCapacity)
    {
        using var scope = setup.ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetService<DatabaseContext>() ?? 
                      throw new NullReferenceException("User repository is null");
        
        var user = new User(username, email, timeCapacity);
        await context.Users.AddAsync(user);
        await context.SaveChangesAsync();
        return user;
    }
}
