using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.Models;
using CookBook.Application.Shared;
using CookBook.Domain;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Recipes;

/// <summary>
/// Everything the user can do with recipes.
/// Methods that change data load the recipe, let it apply its own rules and save only when everything succeeded.
/// Methods that only read data select the response directly in the database query.
/// They never change the entities, so they turn off change tracking by `AsNoTracking`.
/// </summary>
public class RecipeService(
    IRecipeRepository recipeRepository,
    IIngredientRepository ingredientRepository,
    ICookBookDbContext dbContext)
{
    public async Task<Result<PagedResult<RecipeListResponse>>> GetListAsync(
        RecipeFilter filter,
        PagingOptions pagingOptions,
        CancellationToken cancellationToken = default)
    {
        var query = ApplyFilter(filter, dbContext.Recipes.AsNoTracking());

        var totalItemsCount = await query.CountAsync(cancellationToken);

        var items = await SelectListResponse(query.ApplyPaging(pagingOptions)).ToListAsync(cancellationToken);

        return Result.Success(new PagedResult<RecipeListResponse>
        {
            Items = items,
            TotalItemsCount = totalItemsCount,
            PageIndex = pagingOptions.PageIndex,
            PageSize = pagingOptions.PageSize
        });
    }

    public async Task<Result<List<RecipeListResponse>>> GetListByIngredientIdAsync(
        Guid ingredientId,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Recipes
            .AsNoTracking()
            .Where(r => r.Ingredients.Any(i => i.IngredientId == ingredientId));

        return Result.Success(await SelectListResponse(query).ToListAsync(cancellationToken));
    }

    public async Task<Result<List<RecipeListResponse>>> GetListByIngredientNameAsync(
        string ingredientNameSubstring,
        CancellationToken cancellationToken = default)
    {
        var query = dbContext.Recipes
            .AsNoTracking()
            .Where(r => r.Ingredients.Any(i => i.Ingredient.Name.ToLower().Contains(ingredientNameSubstring.ToLower())));

        return Result.Success(await SelectListResponse(query).ToListAsync(cancellationToken));
    }

    public async Task<Result<RecipeResponse>> GetDetailAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await dbContext.Recipes
            .AsNoTracking()
            .Where(r => r.Id == id)
            .Select(r => new RecipeResponse(
                r.Id,
                r.Name,
                r.Description,
                r.ImageUrl,
                r.Duration,
                r.Type,
                r.Ingredients
                    .Select(i => new RecipeIngredientResponse(
                        i.Id,
                        i.IngredientId,
                        i.Amount,
                        i.Unit,
                        i.Ingredient.Name,
                        i.Ingredient.ImageUrl))
                    .ToList(),
                r.Reviews
                    .OrderByDescending(review => review.CreatedAt)
                    .Select(review => new RecipeReviewResponse(review.Id, review.Mark, review.Description))
                    .ToList(),
                // Not `r.AverageMark`: it is computed in C#, so EF Core would have to load the whole recipe because of it.
                r.Reviews.Average(review => (decimal?)review.Mark)))
            .FirstOrDefaultAsync(cancellationToken);

        return recipe is null
            ? Result.Failure<RecipeResponse>(RecipeErrors.RecipeNotFoundError(id))
            : Result.Success(recipe);
    }

    public async Task<Result<Guid>> CreateAsync(RecipeCreateRequest request, CancellationToken cancellationToken = default)
    {
        var ingredients = (request.Ingredients ?? [])
            .Select(i => new RecipeIngredientData(i.IngredientId, i.Amount, i.Unit))
            .ToList();

        var ingredientsResult = await CheckIngredientsExistAsync(ingredients);
        if (ingredientsResult.IsFailure)
            return Result.Failure<Guid>(ingredientsResult.Error);

        var result = Recipe.Create(
            request.Name,
            request.Description,
            request.ImageUrl,
            request.Duration,
            request.Type,
            ingredients);
        if (result.IsFailure)
            return Result.Failure<Guid>(result.Error);

        recipeRepository.Add(result.Value);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(result.Value.Id);
    }

    public async Task<Result<Guid>> UpdateAsync(RecipeUpdateWithIngredientsRequest request, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepository.GetByIdAsync(request.Id);
        if (recipe is null)
            return Result.Failure<Guid>(RecipeErrors.RecipeNotFoundError(request.Id));

        if (request.Name is not null)
        {
            var result = recipe.UpdateName(request.Name);
            if (result.IsFailure)
                return Result.Failure<Guid>(result.Error);
        }

        if (request.Description is not null)
        {
            var result = recipe.UpdateDescription(request.Description);
            if (result.IsFailure)
                return Result.Failure<Guid>(result.Error);
        }

        // Unlike the other fields, a missing image means that the recipe has no image, so that it can be removed.
        var restResult = recipe.UpdateRest(request.ImageUrl, request.Duration, request.Type);
        if (restResult.IsFailure)
            return Result.Failure<Guid>(restResult.Error);

        if (request.Ingredients is not null)
        {
            var ingredients = request.Ingredients
                .Select(i => new RecipeIngredientData(i.IngredientId, i.Amount, i.Unit))
                .ToList();

            var ingredientsResult = await CheckIngredientsExistAsync(ingredients);
            if (ingredientsResult.IsFailure)
                return Result.Failure<Guid>(ingredientsResult.Error);

            var result = recipe.UpdateIngredients(ingredients);
            if (result.IsFailure)
                return Result.Failure<Guid>(result.Error);
        }

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success(recipe.Id);
    }

    public async Task<Result> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepository.GetByIdAsync(id);
        if (recipe is null)
            return Result.Failure(RecipeErrors.RecipeNotFoundError(id));

        recipeRepository.Delete(recipe);
        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result> RemoveIngredientsAsync(Guid recipeId, Guid ingredientId, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepository.GetByIdAsync(recipeId);
        if (recipe is null)
            return Result.Failure(RecipeErrors.RecipeNotFoundError(recipeId));

        var result = recipe.RemoveIngredientsByIngredientId(ingredientId);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    public async Task<Result<Guid>> AddReviewAsync(Guid recipeId, AddRecipeReviewRequest request, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepository.GetByIdAsync(recipeId);
        if (recipe is null)
            return Result.Failure<Guid>(RecipeErrors.RecipeNotFoundError(recipeId));

        var result = recipe.AddReview(request.Rating, request.Comment);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(cancellationToken);

        return result;
    }

    public async Task<Result> RemoveReviewAsync(Guid recipeId, Guid reviewId, CancellationToken cancellationToken = default)
    {
        var recipe = await recipeRepository.GetByIdAsync(recipeId);
        if (recipe is null)
            return Result.Failure(RecipeErrors.RecipeNotFoundError(recipeId));

        var result = recipe.RemoveReview(reviewId);
        if (result.IsFailure)
            return result;

        await dbContext.SaveChangesAsync(cancellationToken);

        return Result.Success();
    }

    private async Task<Result> CheckIngredientsExistAsync(IEnumerable<RecipeIngredientData> ingredients)
    {
        // One query for all ingredients. A query in a loop would be sent once for each of them.
        var ingredientIds = ingredients.Select(ingredient => ingredient.IngredientId).ToList();
        var missingIds = await ingredientRepository.GetMissingIdsAsync(ingredientIds);

        return missingIds.Count > 0
            ? Result.Failure(IngredientErrors.IngredientNotFoundError(missingIds[0]))
            : Result.Success();
    }

    private static IQueryable<RecipeListResponse> SelectListResponse(IQueryable<Recipe> query)
        => query.Select(r => new RecipeListResponse(r.Id, r.Name, r.ImageUrl, r.Type));

    private static IQueryable<Recipe> ApplyFilter(RecipeFilter filter, IQueryable<Recipe> queryable)
    {
        if (!string.IsNullOrEmpty(filter.Name))
        {
            var nameFilter = $"%{filter.Name}%";
            queryable = queryable.Where(r => EF.Functions.Like((string)r.Name, nameFilter));
        }

        if (filter.RecipeType is not null)
        {
            queryable = queryable.Where(r => r.Type == filter.RecipeType);
        }

        if (filter.MinimalDuration.HasValue)
        {
            var minResult = RecipeDuration.CreateObject(filter.MinimalDuration.Value);
            if (minResult.IsSuccess)
            {
                queryable = queryable.Where(r => r.Duration >= minResult.Value);
            }
        }

        if (filter.MaximalDuration.HasValue)
        {
            var maxResult = RecipeDuration.CreateObject(filter.MaximalDuration.Value);
            if (maxResult.IsSuccess)
            {
                queryable = queryable.Where(r => r.Duration <= maxResult.Value);
            }
        }
        
        queryable = filter.SortParameter switch
        {
            RecipeSortParameter.Name => filter.IsSortAscending 
                ? queryable.OrderBy(r => ((string)r.Name).ToUpper()).ThenBy(r => r.Name)
                : queryable.OrderByDescending(r => ((string)r.Name).ToUpper()).ThenByDescending(r => r.Name),
            
            RecipeSortParameter.Type => filter.IsSortAscending
                ? queryable.OrderBy(r => r.Type)
                : queryable.OrderByDescending(r => r.Type),
            
            RecipeSortParameter.Duration => filter.IsSortAscending
                ? queryable.OrderBy(r => r.Duration)
                : queryable.OrderByDescending(r => r.Duration),
            
            RecipeSortParameter.CreatedAt => filter.IsSortAscending
                ? queryable.OrderBy(r => r.CreatedAt)
                : queryable.OrderByDescending(r => r.CreatedAt),
            
            RecipeSortParameter.ModifiedAt => filter.IsSortAscending
                ? queryable.OrderBy(r => r.ModifiedAt)
                : queryable.OrderByDescending(r => r.ModifiedAt),
            
            _ => queryable.OrderBy(r => ((string)r.Name).ToUpper()).ThenBy(r => r.Name)
        };
        return queryable;
    }
}
