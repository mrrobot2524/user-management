namespace UserManagement.Infrastructure.Email;

internal sealed record EmailMessage(string ToAddress, string ToName, string Subject, string HtmlBody);

internal interface IEmailSender
{
    Task SendAsync(EmailMessage message, CancellationToken cancellationToken);
}