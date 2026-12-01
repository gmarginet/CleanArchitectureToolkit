namespace Cat.Outbox.EFCore;

/// <summary>
/// The lease of the outbox sender, as one row of the table <c>CatOutboxLease</c>.
/// Only the instance that holds the lease sends, so several instances of a service never send the same row.
/// </summary>
public class CatOutboxLease
{
    /// <summary>
    /// The name of the row that the sender uses.
    /// </summary>
    public const string SenderLeaseName = "sender";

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
