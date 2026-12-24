using MediatR;

namespace CookBook.Domain.Shared;

public interface IDomainEvent : INotification
{
    Guid Id { get; }
    DateTime CreatedAt { get; }
}
