using Todo.Domain.Todo.Enums;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Contracts;

public class ChangeTodoStatusCommand : TransactionalCommand
{
    public int TaskId { get; set; }
    
    public TodoStatus NewStatus { get; set; }
}