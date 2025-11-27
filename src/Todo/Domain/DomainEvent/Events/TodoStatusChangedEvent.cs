using Todo.Domain.Todo.Enums;
using Todo.SharedKernel.ApplicationService;

namespace Todo.Domain.DomainEvent.Events;

public record TodoStatusChangedEvent(TodoStatus TodoStatus, string TodoTitle, string Email) : IEvent;