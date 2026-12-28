using System.Collections.Concurrent;
using UserManagement.Application.Abstractions;

namespace UserManagement.IntegrationTests;

public sealed class FakeEmailQueue : IConfirmationEmailQueue
{
    private readonly ConcurrentQueue<ConfirmationEmail> _emails = new();

    public void Enqueue(ConfirmationEmail email)
    {
        _emails.Enqueue(email);
    }

    public string GetToken(string recipientEmail)
    {
        return _emails.Single(email => email.RecipientEmail == recipientEmail).Token;
    }
}