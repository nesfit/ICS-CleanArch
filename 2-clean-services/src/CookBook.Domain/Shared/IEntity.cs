namespace CookBook.Domain.Shared;

public interface IEntity
{
    Guid Id { get; }
    DateTime CreatedAt { get; set; }
    DateTime? ModifiedAt { get; set; }
}
