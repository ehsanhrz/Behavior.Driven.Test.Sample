using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Contracts;

public class ChangeUserTimeCapacityCommand : TransactionalCommand
{
    public int UserId { get; set; }
    
    public int NewTimeCapacity { get; set; }
}
