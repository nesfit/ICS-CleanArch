using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfRecipeRepository(CookBookDbContext dbContext) : EfRepository<Recipe>(dbContext), IRecipeRepository
{
    // The recipe is an aggregate, so it is always loaded together with its ingredients and reviews.
    public override async Task<Recipe?> GetByIdAsync(Guid id)
        => await DbSet
            .Include(recipe => recipe.Ingredients)
            .Include(recipe => recipe.Reviews)
            .SingleOrDefaultAsync(recipe => recipe.Id == id);

    public async Task<int> GetRecipeCountByIngredientIdAsync(Guid ingredientId)
        => await DbSet.CountAsync(recipe => recipe.Ingredients.Any(ingredient => ingredient.IngredientId == ingredientId));
}
