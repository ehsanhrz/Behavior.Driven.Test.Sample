using Integration.BaseSetup;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.MsSql;
using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.DomainServices;
using Todo.Domain.Todo.Services;
using Todo.Domain.User.Services;
using Todo.Infrastructure.DomainServicesImplementation;
using Todo.SharedKernel.ApplicationService;
using Todo.SharedKernel.Infrastructure;

namespace Integration.Application.Commands;

public class CommandsTestSetup : IAsyncDisposable
{
    public readonly IServiceProvider ServiceProvider;

    public CommandsTestSetup()
    {
        MsSqlContainer = ContainerSetup.CreateMsSqlContainer();
        ServiceProvider = PrepareServiceProvider();

        using var scope = ServiceProvider.CreateScope();
        var context = scope.ServiceProvider.GetService<DatabaseContext>() ??
                      throw new NullReferenceException("The database context is null");
        
        context.Database.Migrate();
    }

    public async ValueTask DisposeAsync()
    {
        await MsSqlContainer.DisposeAsync();
    }

    private IServiceProvider PrepareServiceProvider()
    {
        var serviceCollection = new ServiceCollection();
        
        serviceCollection.AddLogging();
        
        serviceCollection.AddDbContext<DatabaseContext>(options =>
            options.UseSqlServer(MsSqlContainer.GetConnectionString()));

        serviceCollection.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(CreateUserCommand).Assembly);
                cfg.AddRequestPostProcessor<EventPipelineBehavior>();
            }).AddTransient(typeof(IPipelineBehavior<,>), typeof(CommandPipelineNonTransactionalBehavior<,>))
            .AddTransient(typeof(IPipelineBehavior<,>), typeof(CommandPipelineTransactionalBehavior<,>));

        serviceCollection.AddScoped<ITodoRepository, TodoRepository>();
        serviceCollection.AddScoped<IUserRepository, UserRepository>();
        serviceCollection.AddScoped<IEmailSender, DummyEmailSender>();

        return serviceCollection.BuildServiceProvider();
    }

    private MsSqlContainer MsSqlContainer { get; }
}