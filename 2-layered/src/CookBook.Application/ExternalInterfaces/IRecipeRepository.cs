using CookBook.Domain.Recipes;

namespace CookBook.Application.ExternalInterfaces;

public interface IRecipeRepository : IRepository<Recipe>
{
    Task<int> GetRecipeCountByIngredientIdAsync(Guid ingredientId);
}
