using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes.ValueObjects;

public record RecipeName : IValueObject<string>, IValueObjectFactory<RecipeName, string>
{
    public string Value { get; }

    private RecipeName(string value)
    {
        Value = value;
    }

    public static Result<RecipeName> CreateObject(string value)
    {
        return string.IsNullOrWhiteSpace(value) || value.Length < 3
            ? Result.Failure<RecipeName>(RecipeValueObjectsErrors.RecipeNameNotInvalidError())
            : Result.Success(new RecipeName(value));
    }

    public static implicit operator string(RecipeName name) => name.Value;
}
