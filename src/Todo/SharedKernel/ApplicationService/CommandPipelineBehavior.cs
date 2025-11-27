using MediatR;
using Microsoft.EntityFrameworkCore;
using Todo.SharedKernel.Infrastructure;

namespace Todo.SharedKernel.ApplicationService;

public class CommandPipelineTransactionalBehavior<TCommand, TCommandResponse>(
    DatabaseContext dbContext,
    ILogger<CommandPipelineTransactionalBehavior<TCommand, TCommandResponse>> logger)
    : IPipelineBehavior<TCommand, TCommandResponse>
    where TCommand : TransactionalCommand where TCommandResponse : CommandResponse
{
    public async Task<TCommandResponse> Handle(
        TCommand request,
        RequestHandlerDelegate<TCommandResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TCommand).Name;
        
        using (logger.BeginScope(new Dictionary<string, object>
               {
                   ["CommandId"] = request.CommandId,
                   ["CommandCreated"] = request.CommandCreated,
                   ["RequestName"] = requestName
               }))
        {
            logger.LogInformation("Started handling {@RequestName} with transaction", requestName);

            await using var transaction = await dbContext.Database.BeginTransactionAsync(cancellationToken);
            CommandResponse? response = null;

            try
            {
                response = await next();
                await dbContext.SaveChangesAsync(cancellationToken);
                await transaction.CommitAsync(cancellationToken);

                logger.LogInformation("Successfully committed transaction for {@RequestName}", requestName);
                return response as TCommandResponse ??
                       throw new InvalidOperationException("Could not type cast the query");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while handling {@RequestName}. Rolling back transaction.", requestName);
                
                if (response != null) response.Events = null;
                await transaction.RollbackAsync(cancellationToken);
                return (TCommandResponse)new CommandResponse(CommandResponseType.Error, ex.Message);
            }
        }
    }
}

public class CommandPipelineNonTransactionalBehavior<TCommand, TCommandResponse>(
    DatabaseContext dbContext,
    ILogger<CommandPipelineNonTransactionalBehavior<TCommand, TCommandResponse>> logger)
    : IPipelineBehavior<TCommand, TCommandResponse>
    where TCommand : NonTransactionalCommand where TCommandResponse : CommandResponse
{
    public async Task<TCommandResponse> Handle(
        TCommand request,
        RequestHandlerDelegate<TCommandResponse> next,
        CancellationToken cancellationToken)
    {
        var requestName = typeof(TCommand).Name;
        
        using (logger.BeginScope(new Dictionary<string, object>
               {
                   ["CommandId"] = request.CommandId,
                   ["CommandCreated"] = request.CommandCreated,
                   ["RequestName"] = requestName
               }))
        {
            logger.LogInformation("Started handling {RequestName} without transaction", requestName);

            CommandResponse? response = null;
            try
            {
                response = await next();
                await dbContext.SaveChangesAsync(cancellationToken);

                logger.LogInformation("Successfully handled {RequestName} without transaction", requestName);
                return response as TCommandResponse ??
                       throw new InvalidOperationException("Could not type cast the query");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "An error occurred while handling {RequestName}.", requestName);
                if (response != null) response.Events = null;
                return (TCommandResponse)new CommandResponse(CommandResponseType.Error, ex.Message);
            }
        }
    }
}

