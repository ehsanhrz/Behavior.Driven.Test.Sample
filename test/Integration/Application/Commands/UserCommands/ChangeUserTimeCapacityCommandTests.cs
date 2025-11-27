using Todo.ApplicationService.Commands.Contracts;
using Todo.Domain.User;
using Todo.SharedKernel.ApplicationService;

namespace Integration.Application.Commands.UserCommands;

[Collection("UserCommandsTestsCollection")]
public class ChangeUserTimeCapacityCommandTests : BaseCommandsTests
{
    private User TestUser { get; set; } = null!;

    public ChangeUserTimeCapacityCommandTests(CommandsTestSetup setup) : base(setup)
    {
        PrepareTestData().Wait();
    }

    [Fact]
    public async Task ChangeUserTimeCapacity_WhenNewCapacityCoversActiveTodos_ShouldUpdate()
    {
        await CreateTodoForUserAsync(3);
        await CreateTodoForUserAsync(4);

        var command = new ChangeUserTimeCapacityCommand
        {
            UserId = TestUser.Id,
            NewTimeCapacity = 7,
        };

        var response = await ExecuteCommandAsync(command);

        Assert.Equal(CommandResponseType.Success, response.ResponseType);

        var user = await GetUserAsync(TestUser.Id);
        Assert.Equal(7, user.TimeCapacity);
    }

    [Fact]
    public async Task ChangeUserTimeCapacity_WhenNewCapacityBelowActiveTodos_ShouldReturnError()
    {
        await CreateTodoForUserAsync(3);
        await CreateTodoForUserAsync(4);

        var command = new ChangeUserTimeCapacityCommand
        {
            UserId = TestUser.Id,
            NewTimeCapacity = 6,
        };

        var response = await ExecuteCommandAsync(command);

        Assert.Equal(CommandResponseType.Error, response.ResponseType);

        var user = await GetUserAsync(TestUser.Id);
        Assert.Equal(TestUser.TimeCapacity, user.TimeCapacity);
    }

    private async Task PrepareTestData()
    {
        var (username, email, timeCapacity) = GenerateUserDetails();
        TestUser = await CreateUserForTest(username, email, timeCapacity);
    }

    private async Task CreateTodoForUserAsync(int requiredTime)
    {
        var command = new CreateTodoCommand
        {
            UserId = TestUser.Id,
            Title = "Test Todo " + Guid.NewGuid(),
            Description = "Test description",
            TimeRequired = requiredTime,
        };

        var response = await ExecuteCommandAsync(command);
        Assert.Equal(CommandResponseType.Success, response.ResponseType);
    }
}
