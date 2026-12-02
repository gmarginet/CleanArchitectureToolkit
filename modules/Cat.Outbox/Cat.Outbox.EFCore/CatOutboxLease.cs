namespace Cat.Outbox.EFCore;

/// <summary>
/// The lease of the outbox sender, as one row of the table <c>CatOutboxLease</c>.
/// Only the instance that holds the lease sends, so in normal work several instances of a service do not send the same row.
/// A row can still go twice after a crash, or when one send takes longer than the lease, so the receiver handles a message more than once.
/// </summary>
public class CatOutboxLease
{
    /// <summary>
    /// The name of the row that the sender uses.
    /// </summary>
    public const string SenderLeaseName = "sender";

    /// <summary>
    /// The most characters of <see cref="Name"/>.
    /// </summary>
    public const int NameMaxLength = 100;

    /// <summary>
    /// The most characters of <see cref="Holder"/>.
    /// </summary>
    public const int HolderMaxLength = 200;

    /// <summary>
    /// The name of the lease. The sender uses <see cref="SenderLeaseName"/>.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The sender that holds the lease.
    /// </summary>
    public string Holder { get; set; } = string.Empty;

    /// <summary>
    /// When the lease runs out, unless the holder renews it.
    /// </summary>
    public DateTimeOffset ExpiresAt { get; set; }
}
