using AutoMapper;
using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.Models;
using CookBook.Application.Shared;
using CookBook.Domain;
using CookBook.Domain.Recipes;
using Gridify;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Recipes.Queries;

public record GetRecipeListQuery(IGridifyQuery Query) : IQuery<Paging<RecipeListResponse>>;

internal class GetRecipeListQueryHandler(ICookBookDbContext dbContext, IMapper mapper)
    : IQueryHandler<GetRecipeListQuery, Paging<RecipeListResponse>>
{
    public async Task<Result<Paging<RecipeListResponse>>> Handle(GetRecipeListQuery request, CancellationToken cancellationToken)
        => await dbContext.Recipes
            .AsNoTracking()
            // The default order, the query replaces it when it contains its own.
            .OrderBy(r => ((string)r.Name).ToUpper()).ThenBy(r => r.Name)
            .GridifyToAsync<Recipe, RecipeListResponse>(mapper, request.Query, GridifyMapper.RecipeGridifyMapper, cancellationToken);
}
