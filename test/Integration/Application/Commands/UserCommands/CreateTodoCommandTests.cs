using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.User;
using Todo.SharedKernel.ApplicationService;

namespace Integration.Application.Commands.UserCommands;

[Collection("UserCommandsTestsCollection")]
public class CreateTodoCommandTests : BaseCommandsTests
{
    private User TestUser { get; set; } = null!;

    public CreateTodoCommandTests(CommandsTestSetup setup) : base(setup)
    {
        PrepareTestClass().Wait();
    }
    
    [Fact]
    public async Task CreateTodoCommandHandler_WithValidInputs_ShouldCreateTheTodo()
    {
        // Arrange
        var (title, description, timeRequired) = GenerateTodoDetails();
        
        var command = new CreateTodoCommand
        {
            UserId = TestUser.Id,
            Title = title,
            Description = description,
            TimeRequired = timeRequired,
        };

        // Act
        var commandResponse = await ExecuteCommandAsync(command);

        // Assert
        Assert.NotNull(commandResponse);
        Assert.Equal(CommandResponseType.Success, commandResponse.ResponseType);
        
        // Verify side effects on the database
        await VerifyTodoInDatabaseAsync(TestUser.Id, title, description, timeRequired);
    }

    [Fact]
    public async Task CreateTodoCommandHandler_WithDuplicateTitle_ShouldNotCreateTheTodo()
    {
        // Arrange
        var (title, description, timeRequired) = GenerateTodoDetails();
        
        var command = new CreateTodoCommand
        {
            UserId = TestUser.Id,
            Title = title,
            Description = description,
            TimeRequired = timeRequired,
        };
        
        var firstResponse = await ExecuteCommandAsync(command);
        Assert.Equal(CommandResponseType.Success, firstResponse.ResponseType);
        
        // Act
        var duplicateCommand = new CreateTodoCommand
        {
            UserId = TestUser.Id,
            Title = title,  
            Description = "New Description",
            TimeRequired = 5,
        };

        var commandResponse = await ExecuteCommandAsync(duplicateCommand);
        
        // Assert
        
        Assert.NotNull(commandResponse);
        Assert.Equal(CommandResponseType.Error, commandResponse.ResponseType);
        
        
        var todos = await GetTodosForUserAsync(TestUser.Id);
        Assert.Single(todos);
    }

    private async Task PrepareTestClass()
    {
        var (username, email, timeCapacity) = GenerateUserDetails();
        
        var user = await CreateUserForTest(username, email, timeCapacity);

        TestUser = user;
    }

    private (string title, string description, int timeRequired) GenerateTodoDetails()
    {
        var title = "Test Todo " + Guid.NewGuid();
        var description = "Test description for the todo.";
        var timeRequired = 2;
        
        return (title, description, timeRequired);
    }

    
}
