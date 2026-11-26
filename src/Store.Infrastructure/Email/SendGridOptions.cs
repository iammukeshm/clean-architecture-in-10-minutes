namespace Store.Infrastructure.Email;

// Bound from the "SendGrid" section. Keep the API key in user secrets or an
// environment variable (SendGrid__ApiKey), never in appsettings.json.
public sealed class SendGridOptions
{
    public const string Section = "SendGrid";

    public string ApiKey { get; init; } = string.Empty;
    public string FromEmail { get; init; } = string.Empty;
    public string FromName { get; init; } = "Store";
}
