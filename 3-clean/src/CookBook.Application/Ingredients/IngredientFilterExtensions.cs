using CookBook.Application.Ingredients.Models;
using CookBook.Application.Shared;
using Gridify;

namespace CookBook.Application.Ingredients;

public static class IngredientFilterExtensions
{
    /// <summary>
    /// Converts the filter from a form to a Gridify query. The Web API does not need it, its clients send the query directly.
    /// </summary>
    public static IGridifyQuery ToGridifyQuery(this IngredientFilter filter, PagingOptions paging)
    {
        List<string> conditions = [];

        if (!string.IsNullOrWhiteSpace(filter.Name))
            conditions.Add($"{GridifyMapper.NameWithoutSpaces}=*{filter.Name.Replace(" ", "").EscapeForGridify()}/i");

        if (filter.HasDescription is not null)
            conditions.Add($"{GridifyMapper.HasDescription}={filter.HasDescription}");

        if (filter.HasImage is not null)
            conditions.Add($"{GridifyMapper.HasImage}={filter.HasImage}");

        // The name is the only thing by which ingredients can be sorted.
        var direction = filter.IsSortAscending ? "asc" : "desc";
        var orderBy = $"{GridifyMapper.NameIgnoreCase} {direction}, {nameof(IngredientListResponse.Name)} {direction}";

        // Pages are numbered from 0 in the application and from 1 in Gridify.
        return new GridifyQuery(paging.PageIndex + 1, paging.PageSize, string.Join(",", conditions), orderBy);
    }
}
