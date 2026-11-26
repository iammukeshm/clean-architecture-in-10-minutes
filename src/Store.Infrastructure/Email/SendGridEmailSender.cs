using SendGrid;
using SendGrid.Helpers.Mail;
using Store.Application;

namespace Store.Infrastructure.Email;

// The real provider. Same IEmailSender contract as FakeEmailSender, so switching
// providers is this one class plus one registration line. Nothing in Domain or
// Application changes.
internal sealed class SendGridEmailSender(
    ISendGridClient client,
    SendGridOptions options) : IEmailSender
{
    public async Task SendAsync(string to, string subject, string body, CancellationToken cancellationToken = default)
    {
        var from = new EmailAddress(options.FromEmail, options.FromName);
        var message = MailHelper.CreateSingleEmail(from, new EmailAddress(to), subject, body, htmlContent: null);

        var response = await client.SendEmailAsync(message, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            throw new InvalidOperationException($"SendGrid rejected the email ({(int)response.StatusCode}).");
        }
    }
}
