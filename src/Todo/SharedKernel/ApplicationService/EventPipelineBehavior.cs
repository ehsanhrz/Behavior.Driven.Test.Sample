using MediatR;
using MediatR.Pipeline;

namespace Todo.SharedKernel.ApplicationService;

public class EventPipelineBehavior(IPublisher publisher, ILogger<EventPipelineBehavior> logger)
    : IRequestPostProcessor<Command, CommandResponse>
{
    public async Task Process(Command request, CommandResponse response, CancellationToken cancellationToken)
    {
        try
        {
            var tasks = response.Events?
                .Select(item => publisher.Publish(item, cancellationToken)).ToArray();
            if (tasks != null) await Task.WhenAll(tasks);
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error publishing notifications");
            throw;
        }
    }
}