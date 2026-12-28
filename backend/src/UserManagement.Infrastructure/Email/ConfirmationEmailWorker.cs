using System.Net;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using UserManagement.Application.Abstractions;

namespace UserManagement.Infrastructure.Email;

internal sealed class ConfirmationEmailWorker(
    ConfirmationEmailQueue queue,
    IEmailSender sender,
    IOptions<EmailOptions> options,
    ILogger<ConfirmationEmailWorker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await foreach (var email in queue.ReadAllAsync(stoppingToken))
        {
            try
            {
                await sender.SendAsync(Compose(email), stoppingToken);
            }
            catch (Exception exception) when (!stoppingToken.IsCancellationRequested)
            {
                logger.LogError(exception, "Электронное письмо с подтверждением не было отправлено.");
            }
        }
    }

    private EmailMessage Compose(ConfirmationEmail email)
    {
        var link = $"{options.Value.AppUrl.TrimEnd('/')}/confirm-email?token={email.Token}";
        var name = WebUtility.HtmlEncode(email.RecipientName);
        var body = $"""
            <p>Здравствуйте, {name}!</p>
            <p>Пожалуйста, подтвердите свой адрес электронной почты:</p>
            <p><a href="{link}">{link}</a></p>
            <p>Если вы не регистрировались, проигнорируйте это сообщение.</p>
            """;

        return new EmailMessage(
            email.RecipientEmail,
            email.RecipientName,
            "Подтвердите свой адрес электронной почты.",
            body);
    }
}