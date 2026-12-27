namespace UserManagement.Application.Abstractions;

public sealed record ConfirmationEmail(string RecipientEmail, string RecipientName, string Token);

public interface IConfirmationEmailQueue
{
    void Enqueue(ConfirmationEmail email);
}