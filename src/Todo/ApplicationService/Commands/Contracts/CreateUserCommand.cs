using System.ComponentModel.DataAnnotations;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Contracts;

public class CreateUserCommand : NonTransactionalCommand
{
    [Required]
    public string Username { get; set; } = string.Empty;
    
    [Required]
    public string Email { get; set; } = string.Empty;
    
    [Required]
    public int TimeCapacity { get; set; }
}