using MediatR;

namespace Todo.SharedKernel.ApplicationService;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent;