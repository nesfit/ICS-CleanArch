using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.Models;
using CookBook.Domain;
using CookBook.Domain.Ingredients.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Recipes.Queries;

public record GetRecipeListByContainingIngredientIdQuery(IngredientId IngredientId) : IQuery<List<RecipeListResponse>>;

internal class GetRecipeListByContainingIngredientIdQueryHandler (ICookBookDbContext dbContext) : IQueryHandler<GetRecipeListByContainingIngredientIdQuery, List<RecipeListResponse>>
{
    public async Task<Result<List<RecipeListResponse>>> Handle(GetRecipeListByContainingIngredientIdQuery request, CancellationToken cancellationToken)
    {
        var list = await dbContext.Recipes.Where(recipe => recipe.Ingredients.Any(ri => ri.IngredientId == request.IngredientId))
            .Select(r => new RecipeListResponse(
                r.Id,
                r.Name,
                r.ImageUrl,
                r.Type))
            .ToListAsync(cancellationToken);
        
        return (Result.Success(list));
    }
}
