using Todo.Domain.Todo.Enums;
using Todo.SharedKernel.Domain;

namespace Todo.Domain.Todo;

public class Todo : IAggregateRoot
{
    public int Id { get; set; }
    
    public int UserId { get; set; }

    public string Title { get; set; } = null!;

    public string Description { get; set; } = null!;
    
    public int RequiredTimeToComplete { get; set; }

    public TodoStatus Status { get; set; }

    public Todo(string title, string description, int requiredTimeToComplete, int userId)
    {
        Title = title;
        Description = description;
        RequiredTimeToComplete = requiredTimeToComplete;
        Status = TodoStatus.Todo;
        UserId = userId;
    }

    protected Todo()
    {
        
    }

    public void ChangeRequiredTimeToComplete(int timeToComplete)
    {
        if (Status is TodoStatus.InProgress or TodoStatus.Done)
            throw new Exception("Todo is in progress");
        
        RequiredTimeToComplete = timeToComplete;
    }

    public void ChangeStatus(TodoStatus newStatus)
    {
        if (Status is TodoStatus.Done)
            throw new Exception("Todo is already done");
        
        Status = newStatus;
    }
}