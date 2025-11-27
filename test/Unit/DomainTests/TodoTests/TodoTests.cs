using Todo.Domain.Todo.Enums;

namespace Unit.DomainTests.TodoTests;

public class TodoTests
{
    [Theory]
    [InlineData(5, 10)]
    [InlineData(3, 2)]
    public void ChangeRequiredTimeToComplete_WhenTodoIsNotInProgressOrDone_ShouldUpdateTime(int initialTime,
        int newTime)
    {
        // Arrange
        var todo = new Todo.Domain.Todo.Todo("Test Todo", "Description", initialTime, 1);

        // Act
        todo.ChangeRequiredTimeToComplete(newTime);

        // Assert
        Assert.Equal(newTime, todo.RequiredTimeToComplete);
    }

    [Fact]
    public void ChangeRequiredTimeToComplete_WhenTodoIsInProgress_ShouldThrowException()
    {
        // Arrange
        var todo = new Todo.Domain.Todo.Todo("Test Todo", "Description", 10, 1);
        todo.ChangeStatus(TodoStatus.InProgress);

        // Act & Assert
        Assert.Throws<Exception>(() => todo.ChangeRequiredTimeToComplete(15));
    }

    [Fact]
    public void ChangeRequiredTimeToComplete_WhenTodoIsDone_ShouldThrowException()
    {
        // Arrange
        var todo = new Todo.Domain.Todo.Todo("Test Todo", "Description", 10, 1);
        todo.ChangeStatus(TodoStatus.Done);

        // Act & Assert
        var exception = Assert.Throws<Exception>(() => todo.ChangeRequiredTimeToComplete(15));
        Assert.Equal("Todo is in progress", exception.Message);
    }

    [Theory]
    [InlineData(TodoStatus.Todo, TodoStatus.InProgress)]
    [InlineData(TodoStatus.InProgress, TodoStatus.Done)]
    public void ChangeStatus_WhenValidTransition_ShouldUpdateStatus(TodoStatus initialStatus, TodoStatus newStatus)
    {
        // Arrange
        var todo = new Todo.Domain.Todo.Todo("Test Todo", "Description", 5, 1);
        todo.ChangeStatus(initialStatus);
        
        // Act
        todo.ChangeStatus(newStatus);

        // Assert
        Assert.Equal(newStatus, todo.Status);
    }

    [Fact]
    public void ChangeStatus_WhenTodoIsDone_ShouldThrowException()
    {
        // Arrange
        var todo = new Todo.Domain.Todo.Todo("Test Todo", "Description", 5, 1);
        todo.ChangeStatus(TodoStatus.Done);

        // Act & Assert
        Assert.Throws<Exception>(() => todo.ChangeStatus(TodoStatus.InProgress));
    }
}