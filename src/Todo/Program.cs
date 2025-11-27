using MediatR;
using Microsoft.AspNetCore.OpenApi;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using Scalar.AspNetCore;
using Todo.Domain.DomainServices;
using Todo.Domain.Todo.Services;
using Todo.Domain.User.Services;
using Todo.Infrastructure.DomainServicesImplementation;
using Todo.SharedKernel.ApplicationService;
using Todo.SharedKernel.Infrastructure;
using Todo.Utils;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<DatabaseContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Add services to the container.
builder.Services.AddMediatR(cfg => {
        cfg.RegisterServicesFromAssembly(typeof(Program).Assembly);
        cfg.AddRequestPostProcessor<EventPipelineBehavior>();
    }).AddTransient(typeof(IPipelineBehavior<,>), typeof(CommandPipelineNonTransactionalBehavior<,>))
    .AddTransient(typeof(IPipelineBehavior<,>), typeof(CommandPipelineTransactionalBehavior<,>));

builder.Services.AddScoped<ITodoRepository, TodoRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<IEmailSender, DummyEmailSender>();

builder.Services.AddOpenApi(options => {
    options.AddSchemaTransformer<CommandSchemaTransformer>();
});

builder.Services.AddControllers().AddNewtonsoftJson(options =>
{
    // Configure options as needed (optional)
    options.SerializerSettings.ContractResolver = new Newtonsoft.Json.Serialization.DefaultContractResolver();
    options.SerializerSettings.NullValueHandling = NullValueHandling.Ignore;
});


builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAllOrigins", policy =>
    {
        policy.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
});

var app = builder.Build();


app.MapControllers();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

//app.UseHttpsRedirection();

app.MapGet("/ping", () => Results.Ok("pong"));


app.Run();

