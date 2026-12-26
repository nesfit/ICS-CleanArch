using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfIngredientRepository(DbContext dbContext) : EfRepository<Ingredient, IngredientId>(dbContext), IIngredientRepository
{
    public async Task<IReadOnlyList<IngredientId>> GetMissingIdsAsync(IReadOnlyCollection<IngredientId> ids)
    {
        var existingIds = await DbSet
            .Where(ingredient => ids.Contains(ingredient.Id))
            .Select(ingredient => ingredient.Id)
            .ToListAsync();

        return ids.Except(existingIds).ToList();
    }
}
