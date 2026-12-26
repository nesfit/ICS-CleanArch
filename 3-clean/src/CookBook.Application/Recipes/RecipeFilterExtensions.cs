using CookBook.Application.Recipes.Models;
using CookBook.Application.Shared;
using CookBook.Domain.Recipes;
using Gridify;

namespace CookBook.Application.Recipes;

public static class RecipeFilterExtensions
{
    /// <summary>
    /// Converts the filter from a form to a Gridify query. The Web API does not need it, its clients send the query directly.
    /// </summary>
    public static IGridifyQuery ToGridifyQuery(this RecipeFilter filter, PagingOptions paging)
    {
        List<string> conditions = [];

        if (!string.IsNullOrEmpty(filter.Name))
            conditions.Add($"{nameof(RecipeListResponse.Name)}=*{filter.Name.EscapeForGridify()}/i");

        if (filter.RecipeType is not null)
            conditions.Add($"{nameof(RecipeListResponse.RecipeType)}={filter.RecipeType}");

        // The duration of a recipe is always positive, so a limit that is not positive is left out.
        if (filter.MinimalDuration > TimeSpan.Zero)
            conditions.Add($"{nameof(Recipe.Duration)}>={filter.MinimalDuration:c}");

        if (filter.MaximalDuration > TimeSpan.Zero)
            conditions.Add($"{nameof(Recipe.Duration)}<={filter.MaximalDuration:c}");

        var direction = filter.IsSortAscending ? "asc" : "desc";
        var orderBy = filter.SortParameter switch
        {
            RecipeSortParameter.Name => $"{GridifyMapper.NameIgnoreCase} {direction}, {nameof(RecipeListResponse.Name)} {direction}",
            RecipeSortParameter.Type => $"{nameof(RecipeListResponse.RecipeType)} {direction}",
            RecipeSortParameter.Duration => $"{nameof(Recipe.Duration)} {direction}",
            RecipeSortParameter.CreatedAt => $"{nameof(Recipe.CreatedAt)} {direction}",
            RecipeSortParameter.ModifiedAt => $"{nameof(Recipe.ModifiedAt)} {direction}",
            _ => $"{GridifyMapper.NameIgnoreCase}, {nameof(RecipeListResponse.Name)}"
        };

        // Pages are numbered from 0 in the application and from 1 in Gridify.
        return new GridifyQuery(paging.PageIndex + 1, paging.PageSize, string.Join(",", conditions), orderBy);
    }
}
