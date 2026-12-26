using AutoMapper;
using AutoMapper.QueryableExtensions;
using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.Models;
using CookBook.Domain;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Recipes.Queries;

public record GetRecipeListByContainingIngredientNameQuery(string IngredientNameSubstring) : IQuery<List<RecipeListResponse>>;

internal class GetRecipeListByContainingIngredientNameQueryHandler(ICookBookDbContext dbContext, IMapper mapper)
    : IQueryHandler<GetRecipeListByContainingIngredientNameQuery, List<RecipeListResponse>>
{
    public async Task<Result<List<RecipeListResponse>>> Handle(GetRecipeListByContainingIngredientNameQuery request, CancellationToken cancellationToken)
    {
        var list = await dbContext
            .Recipes
            .AsNoTracking()
            .Where(r  => r.Ingredients.Any(recipeIngredient => recipeIngredient.Ingredient.Name.ToLower().Contains(request.IngredientNameSubstring.ToLower())))
            .ProjectTo<RecipeListResponse>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);
        
        return Result.Success(list);
    }
}
