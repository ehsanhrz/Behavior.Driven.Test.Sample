using Todo.Domain.DomainServices;

namespace Todo.Infrastructure.DomainServicesImplementation;

public class DummyEmailSender(ILogger<DummyEmailSender> logger) : IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string message)
    {
        logger.LogInformation("Sending email to {@email} with subject of {@subject} with message {@message}", email,
            subject, message);
        
        return Task.CompletedTask;
    }
}