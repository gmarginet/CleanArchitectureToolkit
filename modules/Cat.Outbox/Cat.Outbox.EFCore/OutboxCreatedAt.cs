namespace Cat.Outbox.EFCore;

/// <summary>
/// Hands out the <see cref="CatOutboxMessage.CreatedAt"/> of new outbox rows, always later than the one before in this process.
/// The sender sends the rows of one entity and session in the order of that time. Two rows that one request adds right after each
/// other could otherwise get the same time, and then their order would be left to chance.
/// </summary>
internal static class OutboxCreatedAt
{
    // PostgreSQL keeps whole microseconds, so every time is cut to a whole microsecond and the next one is at least one later.
    private const long TicksPerMicrosecond = TimeSpan.TicksPerMillisecond / 1000;

    private static long _lastTicks;

    /// <summary>
    /// Returns <paramref name="now"/> cut to a whole microsecond in UTC, or one microsecond after the last time it returned when that is later.
    /// </summary>
    /// <param name="now">The time of the clock.</param>
    /// <returns>The time for the new row.</returns>
    public static DateTimeOffset Next(DateTimeOffset now)
    {
        var ticks = now.UtcTicks - (now.UtcTicks % TicksPerMicrosecond);
        while (true)
        {
            var last = Interlocked.Read(ref _lastTicks);
            var next = Math.Max(ticks, last + TicksPerMicrosecond);
            if (Interlocked.CompareExchange(ref _lastTicks, next, last) == last)
            {
                return new DateTimeOffset(next, TimeSpan.Zero);
            }
        }
    }
}
