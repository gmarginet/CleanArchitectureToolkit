using Cat.Sagas.Abstractions;
using Microsoft.EntityFrameworkCore;

namespace Cat.Sagas.EFCore;

/// <summary>
/// Adds the saga tables to the model of a <c>DbContext</c>.
/// </summary>
public static class ModelBuilderExtensions
{
    /// <summary>
    /// Maps <see cref="CatSagaInstance"/> to the table <c>CatSagas</c>, and <see cref="CatSagaWaitRow"/> to the table <c>CatSagaWaits</c>.
    /// The version is the concurrency token. A wait row goes when its instance is deleted.
    /// Call it from <c>OnModelCreating</c>. Add a migration afterwards, so the tables exist.
    /// </summary>
    /// <param name="modelBuilder">The model builder of the context.</param>
    /// <returns>The same model builder, so calls can be chained.</returns>
    public static ModelBuilder AddCatSagas(this ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CatSagaInstance>(entity =>
        {
            entity.ToTable("CatSagas");
            entity.HasKey(row => row.Id);
            entity.Property(row => row.Id).ValueGeneratedNever();
            entity.Property(row => row.WorkflowType).HasMaxLength(260).IsRequired();
            entity.Property(row => row.State).IsRequired();
            entity.Property(row => row.Version).IsConcurrencyToken();
            entity.Ignore(row => row.NewWaitIds);

            // Serves the cleanup of finished instances and the list of instances that wait too long.
            entity.HasIndex(row => new { row.Status, row.UpdatedAt });
        });

        modelBuilder.Entity<CatSagaWaitRow>(entity =>
        {
            entity.ToTable("CatSagaWaits");
            entity.HasKey(row => row.WaitId);
            entity.Property(row => row.WaitId).ValueGeneratedNever();
            entity.HasOne<CatSagaInstance>().WithMany().HasForeignKey(row => row.InstanceId).OnDelete(DeleteBehavior.Cascade);
            entity.HasIndex(row => row.InstanceId);
        });

        return modelBuilder;
    }
}
