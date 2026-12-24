using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Infrastructure.Repositories;

public class InMemoryRecipeRepository : InMemoryRepository<Recipe, RecipeId>, IRecipeRepository
{
    public int GetRecipeCountByContainingIngredientId(IngredientId ingredientId)
    {
        return Store.Values.Count(recipe => recipe.Ingredients.Any(ri => ri.IngredientId == ingredientId));
    }
    
    public Task<Recipe?> GetRecipeWithIngredientsByIdAsync(RecipeId id)
    {
        return GetByIdAsync(id); 
    }
}

