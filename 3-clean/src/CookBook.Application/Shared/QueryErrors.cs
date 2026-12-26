using CookBook.Domain;

namespace CookBook.Application.Shared;

public static class QueryErrors
{
    public static Error InvalidQueryError(string reason) =>
        new("QueryErrors.InvalidQueryError", $"Invalid filter or sorting: {reason}", reason);
}
