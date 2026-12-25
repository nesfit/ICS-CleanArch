namespace CookBook.Domain.Shared;

/// <summary>
/// Marks an entity that is loaded and saved as a whole, together with the entities it owns.
/// Only aggregate roots have a repository.
/// </summary>
public interface IAggregateRoot : IEntity;
