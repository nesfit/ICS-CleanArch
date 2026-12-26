using System.Text.RegularExpressions;
using AutoMapper;
using AutoMapper.QueryableExtensions;
using CookBook.Domain;
using Gridify;
using Gridify.EntityFramework;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Application.Shared;

public static partial class GridifyExtensions
{
    /// <summary>
    /// Filters, sorts and pages the entities by Gridify and maps the page to responses by AutoMapper.
    /// Everything happens in SQL, so only the columns needed by the response are loaded.
    /// A query that is not valid, for example because it uses an unknown field, ends as a failure.
    /// </summary>
    public static async Task<Result<Paging<TResponse>>> GridifyToAsync<TEntity, TResponse>(
        this IQueryable<TEntity> queryable,
        IMapper mapper,
        IGridifyQuery query,
        IGridifyMapper<TEntity> gridifyMapper,
        CancellationToken cancellationToken)
    {
        if (!query.IsValid(out List<string> errors, gridifyMapper))
            return Result.Failure<Paging<TResponse>>(QueryErrors.InvalidQueryError(string.Join(" ", errors)));

        QueryablePaging<TEntity> page;
        try
        {
            page = await queryable.GridifyQueryableAsync(query, gridifyMapper, cancellationToken);
        }
        // Some mistakes are found only when the query is translated, for example an operator that has no meaning
        // for the type of the field. Errors of the database are other exceptions and they are not caught here.
        catch (Exception exception) when (exception is InvalidOperationException or ArgumentException or FormatException)
        {
            return Result.Failure<Paging<TResponse>>(
                QueryErrors.InvalidQueryError("The operator or the value can not be used with this field."));
        }

        var data = await page.Query
            .ProjectTo<TResponse>(mapper.ConfigurationProvider)
            .ToListAsync(cancellationToken);

        return Result.Success(new Paging<TResponse>(page.Count, data));
    }

    /// <summary>
    /// Text written by the user may contain characters that have a meaning in the filter, for example a comma.
    /// </summary>
    internal static string EscapeForGridify(this string value) => SpecialCharacters().Replace(value, @"\$1");

    [GeneratedRegex(@"([(),|\\]|/i)")]
    private static partial Regex SpecialCharacters();
}
