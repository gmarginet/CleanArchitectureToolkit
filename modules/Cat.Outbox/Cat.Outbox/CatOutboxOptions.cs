using System;
using Cat.Outbox.Abstractions;

namespace Cat.Outbox;

/// <summary>
/// Settings of the outbox sender.
/// </summary>
public class CatOutboxOptions
{
    /// <summary>
    /// How long the sender waits before it looks for pending messages again. The default is 5 seconds.
    /// It is also the first wait after a failed try.
    /// </summary>
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// The maximum number of messages the sender takes in one round. The default is 50.
    /// </summary>
    public int BatchSize { get; set; } = 50;

    /// <summary>
    /// Which messages a failing message holds back. The default is <see cref="CatOutboxOrderScope.PerEntitySession"/>:
    /// a broken queue or topic only holds back its own messages.
    /// </summary>
    public CatOutboxOrderScope OrderScope { get; set; } = CatOutboxOrderScope.PerEntitySession;

    /// <summary>
    /// How many tries a message gets before the sender marks it as failed and stops trying. The default is 15.
    /// With the default waits, a message is marked as failed after about 45 minutes.
    /// Null means never give up: the message keeps trying and holds back its key until it goes.
    /// Choose null when a receiver breaks if one message is skipped, such as a projection that needs every event in order.
    /// </summary>
    public int? MaxAttempts { get; set; } = 15;

    /// <summary>
    /// The longest wait between two tries of a failing message. The wait starts at <see cref="PollInterval"/>
    /// and doubles after every failed try, until it reaches this value. The default is 5 minutes.
    /// </summary>
    public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromMinutes(5);

    /// <summary>
    /// How long the lease of the sender lasts. Only the instance that holds the lease sends.
    /// It renews the lease at the start of a round, and before a message when less than half of the lease is left,
    /// so a send always starts with at least half of the lease left.
    /// When that instance stops without giving the lease back, another instance takes over after this time. The default is 2 minutes.
    /// Keep half of it longer than one send can take, retries of the transport included.
    /// </summary>
    public TimeSpan LeaseDuration { get; set; } = TimeSpan.FromMinutes(2);

    /// <summary>
    /// Says whether an error of the transport is final, so another try cannot help, such as a message that is too large for the bus.
    /// When it returns true, the sender marks the row as failed at once, as after the last try, and the row no longer holds back its key.
    /// The default is null: every error gets all its tries.
    /// When the function throws, the sender logs a warning and treats the error as one that can pass.
    /// </summary>
    public Func<Exception, bool>? IsFinalError { get; set; }
}
