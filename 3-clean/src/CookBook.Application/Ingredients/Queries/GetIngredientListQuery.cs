using AutoMapper;
using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients.Models;
using CookBook.Application.Shared;
using CookBook.Domain;
using CookBook.Domain.Ingredients;
using Gridify;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Ingredients.Queries;

public record GetIngredientListQuery(IGridifyQuery Query) : IQuery<Paging<IngredientListResponse>>;

internal class GetIngredientListQueryHandler(ICookBookDbContext dbContext, IMapper mapper)
    : IQueryHandler<GetIngredientListQuery, Paging<IngredientListResponse>>
{
    public async Task<Result<Paging<IngredientListResponse>>> Handle(GetIngredientListQuery request, CancellationToken cancellationToken)
        => await dbContext.Ingredients
            .AsNoTracking()
            // The default order, the query replaces it when it contains its own.
            .OrderBy(i => i.Name.ToUpper()).ThenBy(i => i.Name)
            .GridifyToAsync<Ingredient, IngredientListResponse>(mapper, request.Query, GridifyMapper.IngredientGridifyMapper, cancellationToken);
}
