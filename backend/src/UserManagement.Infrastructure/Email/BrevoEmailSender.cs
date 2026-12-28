using System.Net.Http.Json;
using Microsoft.Extensions.Options;

namespace UserManagement.Infrastructure.Email;

internal sealed class BrevoEmailSender(IHttpClientFactory httpClientFactory, IOptions<EmailOptions> options) : IEmailSender
{
    private readonly EmailOptions _options = options.Value;
    public async Task SendAsync(EmailMessage message,CancellationToken cancellationToken)
    {
        using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "https://api.brevo.com/v3/smtp/email");
            request.Headers.Add("api-key", _options.BrevoApiKey);
            request.Content = JsonContent.Create(new
            {
                sender = new { name = _options.FromName, email = _options.FromAddress },
                to = new[] { new { name = message.ToName, email = message.ToAddress } },
                subject = message.Subject,
                htmlContent = message.HtmlBody
            });

                    using var client = httpClientFactory.CreateClient();
                    using var response = await client.SendAsync(request, cancellationToken);
                    response.EnsureSuccessStatusCode();
    }
}