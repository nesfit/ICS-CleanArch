using CookBook.Domain.Shared;

namespace CookBook.Application.ExternalInterfaces;

public interface IRepository<TAggregate, TId>
    where TAggregate : AggregateRootBase<TId> where TId : StronglyTypedId
{
    Task<TAggregate?> GetByIdAsync(TId id);
    void Delete(TAggregate aggregate);
    
    TId Add(TAggregate aggregate);
}
