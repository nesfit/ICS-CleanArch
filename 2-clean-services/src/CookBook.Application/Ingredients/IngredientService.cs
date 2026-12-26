using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Ingredients.Models;
using CookBook.Application.Shared;
using CookBook.Domain;
using CookBook.Domain.Ingredients;
using CookBook.Domain.Ingredients.Errors;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Ingredients;

/// <summary>
/// Everything the user can do with ingredients.
/// Methods that change data load the entity, let it apply its own rules and save only when everything succeeded.
/// Methods that only read data select the response directly in the database query.
/// They never change the entities, so they turn off change tracking by `AsNoTracking`.
/// </summary>
public class IngredientService(
    IRepository<Ingredient> ingredientRepository,
    IRecipeRepository recipeRepository,
    ICookBookDbContext dbContext)
{
    public async Task<Result<PagedResult<IngredientListResponse>>> GetListAsync(
        IngredientFilter filter,
        PagingOptions pagingOptions,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyFilter(filter, dbContext.Ingredients.AsNoTracking());

        var totalItemsCount = await query.CountAsync(cancellationToken);

        var items = await query
            .ApplyPaging(pagingOptions)
            .Select(i => new IngredientListResponse(i.Id, i.Name, i.ImageUrl))
            .ToListAsync(cancellationToken);

        return Result.Success(new PagedResult<IngredientListResponse>
        {
            Items = items,
            TotalItemsCount = totalItemsCount,
            PageIndex = pagingOptions.PageIndex,
            PageSize = pagingOptions.PageSize
        });
    }

    public async Task<Result<IngredientResponse>> GetDetailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ingredient = await dbContext.Ingredients
            .AsNoTracking()
            .Where(i => i.Id == id)
            .Select(i => new IngredientResponse(i.Id, i.Name, i.Description, i.ImageUrl))
            .FirstOrDefaultAsync(cancellationToken);

        return ingredient is null
            ? Result.Failure<IngredientResponse>(IngredientErrors.IngredientNotFoundError(id))
            : Result.Success(ingredient);
    }

    public async Task<Result<Guid>> CreateAsync(IngredientCreateRequest request, CancellationToken cancellationToken = default)
    {
        var result = Ingredient.Create(request.Name, request.Description, request.ImageUrl);
        if (result.IsFailure)
            return Result.Failure<Guid>(result.Error);

        ingredientRepository.Add(result.Value);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(result.Value.Id);
    }

    public async Task<Result<Guid>> UpdateAsync(IngredientUpdateRequest request, CancellationToken cancellationToken = default)
    {
        var ingredient = await ingredientRepository.GetByIdAsync(request.Id);
        if (ingredient is null)
            return Result.Failure<Guid>(IngredientErrors.IngredientNotFoundError(request.Id));

        if (request.Name is not null)
        {
            var result = ingredient.UpdateName(request.Name);
            if (result.IsFailure)
                return Result.Failure<Guid>(result.Error);
        }

        if (request.Description is not null)
        {
            var result = ingredient.UpdateDescription(request.Description);
            if (result.IsFailure)
                return Result.Failure<Guid>(result.Error);
        }

        // Unlike the other fields, a missing image means that the ingredient has no image, so that it can be removed.
        var imageResult = ingredient.UpdateImageUrl(request.ImageUrl);
        if (imageResult.IsFailure)
            return Result.Failure<Guid>(imageResult.Error);

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(ingredient.Id);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var ingredient = await ingredientRepository.GetByIdAsync(id);
        if (ingredient is null)
            return Result.Failure(IngredientErrors.IngredientNotFoundError(id));

        var recipeCount = await recipeRepository.GetRecipeCountByIngredientIdAsync(id);
        if (recipeCount > 0)
            return Result.Failure(IngredientErrors.IngredientIsUsedAndCanNotBeDeletedError(recipeCount));

        ingredientRepository.Delete(ingredient);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private static IQueryable<Ingredient> ApplyFilter(IngredientFilter filter, IQueryable<Ingredient> queryable)
    {
        if (!string.IsNullOrEmpty(filter.Name))
        {
            var nameFilter = $"%{filter.Name.Replace(" ", "")}%";
            queryable = queryable.Where(i => EF.Functions.Like(i.Name.Replace(" ", ""), nameFilter));
        }

        if (filter.HasDescription is not null)
        {
            queryable = filter.HasDescription.Value
                ? queryable.Where(i => i.Description != null)
                : queryable.Where(i => i.Description == null);
        }

        if (filter.HasImage is not null)
        {
            queryable = filter.HasImage.Value
                ? queryable.Where(i => i.ImageUrl != null)
                : queryable.Where(i => i.ImageUrl == null);
        }
        
        queryable = filter.SortParameter switch
        {
            IngredientsSortParameter.Name => filter.IsSortAscending
                ? queryable.OrderBy(r => r.Name.ToUpper()).ThenBy(r => r.Name)
                : queryable.OrderByDescending(r => r.Name.ToUpper()).ThenByDescending(r => r.Name),
            
            _ => queryable.OrderBy(r => r.Name.ToUpper()).ThenBy(r => r.Name)
        };
        return queryable;
    }
}
