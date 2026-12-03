using Cat.Messaging.Abstractions;
using Cat.Sql.Cdc.Abstractions;

namespace Cat.Sql.Cdc.Tests;

internal static class Lsn
{
    // Makes a 10 byte value that sorts by the number.
    public static byte[] Of(int number)
    {
        var bytes = new byte[10];
        bytes[9] = (byte)number;
        bytes[8] = (byte)(number >> 8);
        return bytes;
    }
}

internal sealed class FakeCdcDatabase : ICatCdcDatabase
{
    public List<CatChange> Changes { get; } = [];
    public byte[]? Min { get; set; } = Lsn.Of(1);
    public byte[]? Max { get; set; } = Lsn.Of(100);
    public CatCdcPosition? Position { get; set; }
    public bool ClaimAvailable { get; set; } = true;
    public bool SaveSucceeds { get; set; } = true;
    public List<CatCdcPosition> Saved { get; } = [];
    public List<TimeSpan> SavedLeases { get; } = [];
    public Action? OnRead { get; set; }
    public int Initialized { get; private set; }
    public int Claims;
    public string DatabaseName { get; set; } = "Bookshop";

    public Task EnsureCreatedAsync(string captureInstance, CancellationToken cancellationToken)
    {
        Initialized++;
        return Task.CompletedTask;
    }

    public Task<bool> TryClaimAsync(string captureInstance, string owner, TimeSpan lease, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref Claims);
        return Task.FromResult(ClaimAvailable);
    }

    public Task<CatCdcPosition?> GetPositionAsync(string captureInstance, CancellationToken cancellationToken)
        => Task.FromResult(Position);

    public Task<bool> SavePositionAsync(string captureInstance, string owner, CatCdcPosition position, TimeSpan lease, CancellationToken cancellationToken)
    {
        if (!SaveSucceeds)
        {
            return Task.FromResult(false);
        }

        Position = position;
        Saved.Add(position);
        SavedLeases.Add(lease);
        return Task.FromResult(true);
    }

    public Task<string> GetDatabaseNameAsync(CancellationToken cancellationToken) => Task.FromResult(DatabaseName);

    public int Released;

    public Task ReleaseAsync(string captureInstance, string owner, CancellationToken cancellationToken)
    {
        Interlocked.Increment(ref Released);
        return Task.CompletedTask;
    }

    public Task<byte[]?> GetMinLsnAsync(string captureInstance, CancellationToken cancellationToken) => Task.FromResult(Min);

    public Task<byte[]?> GetMaxLsnAsync(CancellationToken cancellationToken) => Task.FromResult(Max);

    public Task<IReadOnlyList<string>> GetKeyColumnsAsync(string captureInstance, CancellationToken cancellationToken)
        => Task.FromResult<IReadOnlyList<string>>(["Id"]);

    public Task<IReadOnlyList<CatChange>> ReadChangesAsync(string captureInstance, CatCdcPosition after, byte[] toLsn, int batchSize,
        IReadOnlyList<string> keyColumns, CancellationToken cancellationToken)
    {
        OnRead?.Invoke();
        var result = Changes
            .Where(c => CatCdcBinary.Compare(c.Lsn, after.Lsn) > 0
                        || (CatCdcBinary.Compare(c.Lsn, after.Lsn) == 0 && (after.SequenceValue == null || CatCdcBinary.Compare(c.SequenceValue, after.SequenceValue) > 0)))
            .Where(c => CatCdcBinary.Compare(c.Lsn, toLsn) <= 0)
            .Take(batchSize)
            .ToList();
        return Task.FromResult<IReadOnlyList<CatChange>>(result);
    }
}

internal sealed class RecordingSink : ICatChangeSink
{
    public List<(CatChange Change, object Message)> Received { get; } = [];
    public Exception? FailWith { get; set; }

    // Fails only the changes it matches. Null fails every change while FailWith is set.
    public Func<CatChange, bool>? FailWhen { get; set; }

    // Runs before every send, such as to move a fake clock.
    public Action? OnSend { get; set; }

    public int Attempts;

    public Task SendAsync(CatChange change, object message, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref Attempts);
        OnSend?.Invoke();
        if (FailWith != null && (FailWhen == null || FailWhen(change)))
        {
            throw FailWith;
        }

        lock (Received)
        {
            Received.Add((change, message));
        }

        return Task.CompletedTask;
    }
}

// Records what the sink of Cat.Sql.Cdc.Messaging publishes, with the token subject it asked for.
internal sealed class RecordingDirectSender : ICatDirectMessageSender
{
    public List<(ICatMessage Message, CatTokenSubject? Subject)> Sent { get; } = [];

    public IEnumerable<T> Of<T>() => Sent.Select(s => s.Message).OfType<T>();

    public Task PublishAsync(ICatEventMessage message, CatTokenSubject? tokenSubject = null, CancellationToken cancellationToken = default)
    {
        Sent.Add((message, tokenSubject));
        return Task.CompletedTask;
    }

    public Task SendAsync(ICatCommandMessage message, CatTokenSubject? tokenSubject = null, CancellationToken cancellationToken = default)
    {
        Sent.Add((message, tokenSubject));
        return Task.CompletedTask;
    }
}

internal sealed class FakeTransport : ICatMessageTransport
{
    public List<CatOutgoingMessage> Sent { get; } = [];

    public Task SendAsync(CatOutgoingMessage message, CancellationToken cancellationToken = default)
    {
        Sent.Add(message);
        return Task.CompletedTask;
    }
}
