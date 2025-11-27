using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Contracts;

public class ChangeTodoRequiredTimeCommand : TransactionalCommand
{
    public int TaskId { get; set; }
    
    public int NewRequiredTime { get; set; }
}