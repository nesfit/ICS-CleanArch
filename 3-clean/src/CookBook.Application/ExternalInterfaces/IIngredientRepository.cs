using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.ValueObjects;

namespace CookBook.Application.ExternalInterfaces;

public interface IIngredientRepository : IRepository<Ingredient, IngredientId>
{
    /// <summary>
    /// Returns the ids which do not belong to any ingredient, in the order in which they were given.
    /// It is one query for any number of ids.
    /// </summary>
    Task<IReadOnlyList<IngredientId>> GetMissingIdsAsync(IReadOnlyCollection<IngredientId> ids);
}
