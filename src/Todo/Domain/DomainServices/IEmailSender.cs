namespace Todo.Domain.DomainServices;

public interface IEmailSender
{
    public Task SendEmailAsync(string email, string subject, string message);
}