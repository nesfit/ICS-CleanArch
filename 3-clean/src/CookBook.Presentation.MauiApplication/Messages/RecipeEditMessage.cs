using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Presentation.MauiApplication.Messages;

public record RecipeEditMessage
{
    public required RecipeId RecipeId { get; init; }
}
