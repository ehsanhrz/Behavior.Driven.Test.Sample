using System.ComponentModel.DataAnnotations;
using Newtonsoft.Json;
using Todo.Domain.User;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Queries.Contracts;

public class GetUserByUserNameQuery : IQuery<User>
{
    [JsonProperty(PropertyName = "username", DefaultValueHandling = DefaultValueHandling.Ignore,
        NullValueHandling = NullValueHandling.Ignore)]
    [Required]
    public string Username { get; set; } = string.Empty;
}