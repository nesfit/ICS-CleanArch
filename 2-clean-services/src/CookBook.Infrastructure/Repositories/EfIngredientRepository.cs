using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Ingredients;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Infrastructure.Repositories;

public class EfIngredientRepository(CookBookDbContext dbContext) : EfRepository<Ingredient>(dbContext), IIngredientRepository
{
    public async Task<IReadOnlyList<Guid>> GetMissingIdsAsync(IReadOnlyCollection<Guid> ids)
    {
        var existingIds = await DbSet
            .Where(ingredient => ids.Contains(ingredient.Id))
            .Select(ingredient => ingredient.Id)
            .ToListAsync();

        return ids.Except(existingIds).ToList();
    }
}
