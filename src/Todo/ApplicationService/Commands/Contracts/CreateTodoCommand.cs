using System.ComponentModel.DataAnnotations;
using Todo.Domain.Todo.Enums;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Commands.Contracts;

public class CreateTodoCommand : TransactionalCommand
{
    [Required]
    public int UserId { get; set; }
    
    [Required]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Description { get; set; } = string.Empty;
    
    [Required]
    public int TimeRequired { get; set; }
    
    public TodoStatus? Status { get; set; }
}