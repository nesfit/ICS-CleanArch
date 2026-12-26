using CookBook.Domain.Ingredients;

namespace CookBook.Application.ExternalInterfaces;

public interface IIngredientRepository : IRepository<Ingredient>
{
    /// <summary>
    /// Returns the ids which do not belong to any ingredient, in the order in which they were given.
    /// It is one query for any number of ids.
    /// </summary>
    Task<IReadOnlyList<Guid>> GetMissingIdsAsync(IReadOnlyCollection<Guid> ids);
}
