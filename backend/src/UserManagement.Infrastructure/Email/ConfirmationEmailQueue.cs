using System.Threading.Channels;
using UserManagement.Application.Abstractions;

namespace UserManagement.Infrastructure.Email;

internal sealed class ConfirmationEmailQueue : IConfirmationEmailQueue
{
    private readonly Channel<ConfirmationEmail> _channel = Channel.CreateUnbounded<ConfirmationEmail>();

    public void Enqueue(ConfirmationEmail email)
    {
        _channel.Writer.TryWrite(email);
    }

    public IAsyncEnumerable<ConfirmationEmail> ReadAllAsync(CancellationToken cancellationToken)
    {
        return _channel.Reader.ReadAllAsync(cancellationToken);
    }
}