using CookBook.Domain.Shared;

namespace CookBook.Application.ExternalInterfaces;

public interface IRepository<TAggregate> where TAggregate : class, IAggregateRoot
{
    Task<TAggregate?> GetByIdAsync(Guid id);

    void Add(TAggregate aggregate);

    void Delete(TAggregate aggregate);
}
