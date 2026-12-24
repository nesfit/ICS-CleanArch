using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.ValueObjects;

namespace CookBook.Application.ExternalInterfaces;

public interface IIngredientRepository : IRepository<Ingredient, IngredientId>
{
}
