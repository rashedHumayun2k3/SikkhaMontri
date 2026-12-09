namespace SikkhaMontri.BuildingBlocks.Persistence;

/// <summary>Every table: bigint identity id plus created_at / updated_at (UTC), set by <see cref="ModuleDbContext"/>.</summary>
public abstract class Entity
{
    public long Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

/// <summary>Rows that appear in URLs carry a public id (varchar 12 in the main database).</summary>
public interface IHasPublicId
{
    string PublicId { get; set; }
}

/// <summary>Soft delete: rows with deleted_at are hidden by a global query filter.</summary>
public interface ISoftDelete
{
    DateTime? DeletedAt { get; set; }
}
