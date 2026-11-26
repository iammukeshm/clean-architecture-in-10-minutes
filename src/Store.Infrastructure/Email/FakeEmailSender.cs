using Microsoft.Extensions.Logging;
using Store.Application;

namespace Store.Infrastructure.Email;

// Writes the email to the log. Swap this for SendGrid, SMTP or any provider:
// only this class changes, the Domain and Application layers don't.
internal sealed class FakeEmailSender(ILogger<FakeEmailSender> logger) : IEmailSender
{
    public Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Email to {To}: {Subject} - {Body}", to, subject, body);
        return Task.CompletedTask;
    }
}
