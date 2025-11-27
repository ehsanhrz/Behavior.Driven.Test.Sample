using Microsoft.AspNetCore.OpenApi;
using Microsoft.OpenApi;
using Todo.SharedKernel.ApplicationService;

namespace Todo.Utils;

public class CommandSchemaTransformer : IOpenApiSchemaTransformer
{
    public Task TransformAsync(OpenApiSchema schema, OpenApiSchemaTransformerContext context,
        CancellationToken cancellationToken)
    {
        if (context.JsonTypeInfo.Type.BaseType == null ||
            (!context.JsonTypeInfo.Type.BaseType.IsAssignableFrom(typeof(Command)) &&
             !context.JsonTypeInfo.Type.BaseType.IsAssignableFrom(typeof(NonTransactionalCommand)) &&
             !context.JsonTypeInfo.Type.BaseType.IsAssignableFrom(typeof(TransactionalCommand))))
            return Task.CompletedTask;
        
        schema.Properties.Remove("commandCreated");
        schema.Properties.Remove("commandId");

        return Task.CompletedTask;
    }
}
