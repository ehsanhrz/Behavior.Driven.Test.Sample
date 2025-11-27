using Todo.ApplicationService.Commands.Contracts;
using Todo.SharedKernel.ApplicationService;

namespace Integration.Application.Commands.UserCommands;

[Collection("UserCommandsTestsCollection")]
public class CreateUserCommandTests(CommandsTestSetup setup) : BaseCommandsTests(setup)
{

    [Fact]
    public async Task CreateUserCommandHandler_WithValidInputs_ShouldCreateTheUser()
    {
        // Arrange
        var (username, email, timeCapacity) = GenerateUserDetails();
        
        var command = new CreateUserCommand
        {
            Username = username,
            Email = email,
            TimeCapacity = timeCapacity,
        };

        // Act
        var commandResponse = await ExecuteCommandAsync(command);

        // Assert
        Assert.NotNull(commandResponse);
        Assert.Equal(CommandResponseType.Success, commandResponse.ResponseType);
        
        // Verify side effects on the database
        await VerifyUserInDatabaseAsync(username, email, timeCapacity);
    }
    
    [Fact]
    public async Task CreateUserCommandHandler_WithDuplicateUsername_ShouldNotCreateTheUser()
    {
        // Arrange
        var (username, email, timeCapacity) = GenerateUserDetails();
        
        var command = new CreateUserCommand
        {
            Username = username,
            Email = email,
            TimeCapacity = timeCapacity,
        };

        var setupResponse = await ExecuteCommandAsync(command);
        Assert.Equal(CommandResponseType.Success, setupResponse.ResponseType);
        command.Email = "test2@test2.com";

        // Act
        var commandResponse = await ExecuteCommandAsync(command);

        // Assert
        Assert.NotNull(commandResponse);
        Assert.Equal(CommandResponseType.Error, commandResponse.ResponseType);
        
        // Verify side effects on the database
        await VerifyUserInDatabaseAsync(username, email, timeCapacity);
    }
    
    [Fact]
    public async Task CreateUserCommandHandler_WithDuplicateEmail_ShouldNotCreateTheUser()
    {
        // Arrange
        var (username, email, timeCapacity) = GenerateUserDetails();
        
        var command = new CreateUserCommand
        {
            Username = username,
            Email = email,
            TimeCapacity = timeCapacity,
        };

        var setupResponse = await ExecuteCommandAsync(command);
        Assert.Equal(CommandResponseType.Success, setupResponse.ResponseType);
        command.Username = "newUserName";

        // Act
        var commandResponse = await ExecuteCommandAsync(command);

        // Assert
        Assert.NotNull(commandResponse);
        Assert.Equal(CommandResponseType.Error, commandResponse.ResponseType);
        
        // Verify side effects on the database
        await VerifyUserInDatabaseAsync(username, email, timeCapacity);
    }
}
