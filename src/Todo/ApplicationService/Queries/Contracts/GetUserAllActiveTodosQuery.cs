using System.ComponentModel.DataAnnotations;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Queries.Contracts;

public class GetUserAllActiveTodosQuery : IQuery<List<Domain.Todo.Todo>>
{
    [Required]
    public int UserId { get; set; }
}