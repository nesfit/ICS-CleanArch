using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.ExternalInterfaces;

public interface IRecipeRepository : IRepository<Recipe, RecipeId>
{
    int GetRecipeCountByContainingIngredientId(IngredientId ingredientId);
    
    Task<Recipe?> GetRecipeWithIngredientsByIdAsync(RecipeId id); // this is unused in current application, check `GetRecipeDetailQuery` class for explanation
}
