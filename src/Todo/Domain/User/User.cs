using Todo.Domain.Todo.Enums;
using Todo.SharedKernel.Domain;

namespace Todo.Domain.User;

public class User : IAggregateRoot
{
    public int Id { get; set; }

    public string Username { get; set; } = null!;

    public string Email { get; set; } = null!;
    public int TimeCapacity { get; set; }


    public User(string username, string email, int timeCapacity)
    {
        Username = username;
        Email = email;
        TimeCapacity = timeCapacity;
    }

    protected User()
    {
    }

    public void ValidateUserTimeCapacityForNewTask(List<Todo.Todo> todos, Todo.Todo newTodo)
    {
        var totalTime = todos
            .Where(item => item.Status is TodoStatus.Todo or TodoStatus.InProgress)
            .Sum(item => item.RequiredTimeToComplete);

        if (totalTime + newTodo.RequiredTimeToComplete < TimeCapacity) return;

        throw new Exception("User has reached the his time capacity");
    }

    public void ChangeTimeCapacity(int newCapacity, List<Todo.Todo> activeTodos)
    {
        var totalActiveTime = activeTodos
            .Where(item => item.Status is TodoStatus.Todo or TodoStatus.InProgress)
            .Sum(item => item.RequiredTimeToComplete);

        if (newCapacity < totalActiveTime)
            throw new Exception("New capacity is less than active todos total time");

        TimeCapacity = newCapacity;
    }
}
