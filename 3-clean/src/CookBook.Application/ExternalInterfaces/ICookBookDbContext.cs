using CookBook.Domain.Ingredients;
using CookBook.Domain.Recipes;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.ExternalInterfaces;

public interface ICookBookDbContext
{
    DbSet<Ingredient> Ingredients { get;}
    DbSet<Recipe> Recipes { get;}
    DbSet<RecipeIngredient> IngredientInRecipe { get;}
    
    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}
