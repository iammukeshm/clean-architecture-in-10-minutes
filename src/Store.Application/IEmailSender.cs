namespace Store.Application;

// "I need someone who can send emails. I don't care who."
public interface IEmailSender
{
    Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default);
}
