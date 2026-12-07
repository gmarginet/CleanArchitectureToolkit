namespace Cat.EFCore.Entities;

/// <summary>
/// Base class for entities that map a table owned by someone else.
/// Use it when the table belongs to another service, or to another part of the system, in a database you share.
/// Map the entity in your own <c>DbContext</c> to configure a database foreign key to that table, and for nothing else.
/// The table is excluded from migrations, so the owner keeps control of the schema.
/// Do not add a navigation to it, because a navigation lets EF Core write to a table you do not own.
/// Do not use it for your own tables. Use the entity base class of your database for those.
/// </summary>
public class CatReferenceEntityBase
{
    /// <summary>
    /// Gets or sets the unique id of the entity. It is the key.
    /// </summary>
    public Guid Id { get; set; }
}
