using Cat.Outbox.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Cat.Outbox.EFCore;

/// <summary>
/// Adds the outbox tables to the model of a <c>DbContext</c>.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Maps <see cref="CatOutboxMessage"/> to the table <c>CatOutbox</c> and <see cref="CatOutboxLease"/> to the table <c>CatOutboxLease</c>.
    /// Call it from <c>OnModelCreating</c>. Add a migration afterwards, so the tables exist.
    /// </summary>
    /// <param name="modelBuilder">The model builder of the context.</param>
    /// <returns>The same model builder, so calls can be chained.</returns>
    public static ModelBuilder AddCatOutbox(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatOutboxMessage>(entity =>
        {
            entity.ToTable("CatOutbox");
            entity.HasKey(row => row.Id);
            entity.Property(row => row.EntityName).HasMaxLength(260).IsRequired();
            entity.Property(row => row.ContentType).HasMaxLength(100).IsRequired();
            entity.Property(row => row.Subject).HasMaxLength(260).IsRequired();
            entity.Property(row => row.SessionId).HasMaxLength(128);
            entity.Property(row => row.TraceParent).HasMaxLength(CatOutboxMessage.TraceParentMaxLength);
            entity.Property(row => row.LastError).HasMaxLength(CatOutboxFailedItem.LastErrorMaxLength);
            // The pending query looks for rows with no SentAt and no FailedAt, the oldest first. FailedAt is in the index,
            // so the query skips the failed rows and does not look each of them up in the table.
            entity.HasIndex(row => new { row.SentAt, row.FailedAt, row.CreatedAt });
            // The pending query looks for an older row of the same entity and session, see GetPendingAsync of the store.
            entity.HasIndex(row => new { row.EntityName, row.SessionId, row.CreatedAt });
            // GetFailedAsync and the cleanup of failed rows look for rows by the time they failed.
            entity.HasIndex(row => row.FailedAt);
        });

        modelBuilder.Entity<CatOutboxLease>(entity =>
        {
            entity.ToTable("CatOutboxLease");
            entity.HasKey(row => row.Name);
            entity.Property(row => row.Name).HasMaxLength(CatOutboxLease.NameMaxLength);
            entity.Property(row => row.Holder).HasMaxLength(CatOutboxLease.HolderMaxLength).IsRequired();
        });

        return modelBuilder;
    }
}
