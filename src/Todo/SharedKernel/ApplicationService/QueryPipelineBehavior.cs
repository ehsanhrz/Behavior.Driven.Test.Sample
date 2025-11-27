using MediatR;

namespace Todo.SharedKernel.ApplicationService;

public class QueryPipelineBehavior<TQuery, TResponse> : IPipelineBehavior<TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    public async Task<TResponse> Handle(
        TQuery request,
        RequestHandlerDelegate<TResponse> next,
        CancellationToken cancellationToken)
    {
        // You can add caching, logging, etc., here if needed.
        return await next();
    }
}