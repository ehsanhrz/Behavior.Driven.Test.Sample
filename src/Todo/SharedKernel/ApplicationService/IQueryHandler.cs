using MediatR;

namespace Todo.SharedKernel.ApplicationService;

public interface IQueryHandler<in TQuery, TResponse> : IRequestHandler<TQuery, TResponse>
    where TQuery : IQuery<TResponse>;