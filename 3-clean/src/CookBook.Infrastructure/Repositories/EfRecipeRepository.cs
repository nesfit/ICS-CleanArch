using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfRecipeRepository(DbContext dbContext) : EfRepository<Recipe, RecipeId>(dbContext), IRecipeRepository
{
    public override async Task<Recipe?> GetByIdAsync(RecipeId id)
    {
        return await DbSet
            .Include(r => r.Ingredients)
            .Include(r => r.Reviews)
            .SingleOrDefaultAsync(e => e.Id == id);
    }

    public int GetRecipeCountByContainingIngredientId(IngredientId ingredientId)
    {
        return DbSet.Count(recipe => recipe.Ingredients.Any(ri => ri.IngredientId == ingredientId));
    }
    
    public async Task<Recipe?> GetRecipeWithIngredientsByIdAsync(RecipeId id)   // this is not used in current application, check `GetRecipeDetailQuery` class for explanation
    {
        return await DbSet
            .Include(r => r.Ingredients)
            .ThenInclude(i => i.Ingredient)
            .Include(r => r.Reviews)
            .SingleOrDefaultAsync(e => e.Id == id);
    }
}
