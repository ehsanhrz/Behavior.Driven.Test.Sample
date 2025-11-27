using Todo.Domain.Todo.Enums;

namespace Unit.DomainTests.UserTests;

public class UserTests
{
    [Theory]
    [InlineData(10, 6, 5, 6)]
    [InlineData(10, 3, 2, 7)]
    public void ValidateUserTimeCapacityForNewTask_WhenTimeExceedsCapacity_ShouldThrowException(int userTimeCapacity, 
        int todo1Time, 
        int todo2Time, 
        int newTodoTime)
    {
        // Arrange
        var user = new Todo.Domain.User.User("testuser", "testuser@example.com", userTimeCapacity);
        var existingTodos = new List<global::Todo.Domain.Todo.Todo>
        {
            new("Test Todo 1", "Description 1", todo1Time, 1) { Status = TodoStatus.Todo },
            new("Test Todo 2", "Description 2", todo2Time, 1) { Status = TodoStatus.InProgress }
        };
        var newTodo = new global::Todo.Domain.Todo.Todo("New Task", "Description for new task", newTodoTime, 1);

        // Act & Assert
        Assert.Throws<Exception>(() => user.ValidateUserTimeCapacityForNewTask(existingTodos, newTodo));
    }
  
    [Theory]
    [InlineData(10, 3, 2, 4)] 
    [InlineData(10, 2, 5, 2)]
    public void ValidateUserTimeCapacityForNewTask_WhenTimeNotExceedsCapacity_ShouldNotThrowException(int userTimeCapacity, 
        int todo1Time, 
        int todo2Time, 
        int newTodoTime)
    {
        // Arrange
        var user = new Todo.Domain.User.User("testuser", "testuser@example.com", userTimeCapacity);
        var existingTodos = new List<global::Todo.Domain.Todo.Todo>
        {
            new("Test Todo 1", "Description 1", todo1Time, 1) { Status = TodoStatus.Todo },
            new("Test Todo 2", "Description 2", todo2Time, 1) { Status = TodoStatus.InProgress }
        };
        var newTodo = new global::Todo.Domain.Todo.Todo("New Task", "Description for new task", newTodoTime, 1);

        // Act & Assert
        var exception = Record.Exception(() => user.ValidateUserTimeCapacityForNewTask(existingTodos, newTodo));

        // Assert
        Assert.Null(exception);
    }

    [Fact]
    public void ChangeTimeCapacity_WhenNewCapacityBelowActiveTotal_ShouldThrow()
    {
        var user = new Todo.Domain.User.User("testuser", "testuser@example.com", 10);
        var activeTodos = new List<global::Todo.Domain.Todo.Todo>
        {
            new("Test Todo 1", "Description 1", 3, 1) { Status = TodoStatus.InProgress },
            new("Test Todo 2", "Description 2", 4, 1) { Status = TodoStatus.Todo }
        };

        Assert.Throws<Exception>(() => user.ChangeTimeCapacity(6, activeTodos));
    }

    [Fact]
    public void ChangeTimeCapacity_WhenNewCapacityCoversActiveTotal_ShouldUpdate()
    {
        var user = new Todo.Domain.User.User("testuser", "testuser@example.com", 10);
        var activeTodos = new List<global::Todo.Domain.Todo.Todo>
        {
            new("Test Todo 1", "Description 1", 3, 1) { Status = TodoStatus.InProgress },
            new("Test Todo 2", "Description 2", 4, 1) { Status = TodoStatus.Todo }
        };

        user.ChangeTimeCapacity(7, activeTodos);

        Assert.Equal(7, user.TimeCapacity);
    }
}
