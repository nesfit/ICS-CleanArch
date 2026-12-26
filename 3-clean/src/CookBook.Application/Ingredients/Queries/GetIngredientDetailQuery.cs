using AutoMapper;
using AutoMapper.QueryableExtensions;
using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients.Models;
using CookBook.Domain;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Ingredients.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Ingredients.Queries;

public record GetIngredientDetailQuery(IngredientId Id) : IQuery<IngredientResponse>;

internal class GetIngredientDetailQueryHandler(ICookBookDbContext dbContext, IMapper mapper) : IQueryHandler<GetIngredientDetailQuery, IngredientResponse>
{
    public async Task<Result<IngredientResponse>> Handle(GetIngredientDetailQuery request, CancellationToken cancellationToken)
    {
        var ingredient = await dbContext
            .Ingredients
            .AsNoTracking()
            .Where(i => i.Id == request.Id)
            .ProjectTo<IngredientResponse>(mapper.ConfigurationProvider)
            .FirstOrDefaultAsync(cancellationToken);
        
        return ingredient == null
            ? Result.Failure<IngredientResponse>(IngredientErrors.IngredientNotFoundError(request.Id))
            : Result.Success(ingredient);
    }
}
