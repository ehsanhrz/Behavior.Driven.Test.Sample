using MediatR;

namespace Todo.SharedKernel.ApplicationService;

public interface IQuery<out TResponse> : IRequest<TResponse>;
