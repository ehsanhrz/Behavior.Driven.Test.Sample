using Todo.Domain.DomainEvent.Events;
using Todo.Domain.DomainServices;
using Todo.SharedKernel.ApplicationService;

namespace Todo.ApplicationService.Events.DomainEventHandler;

public class TodoStatusChangedEventHandler(IEmailSender emailSender) : IEventHandler<TodoStatusChangedEvent>
{
    public async Task Handle(TodoStatusChangedEvent notification, CancellationToken cancellationToken)
    {
        var subject = "status changed";
        var message = $"The {notification.TodoTitle} status has changed to {notification.TodoStatus.ToString()}";
        
        await emailSender.SendEmailAsync(notification.Email, subject, message);
    }
}