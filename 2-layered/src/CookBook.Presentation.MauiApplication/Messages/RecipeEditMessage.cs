using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Presentation.MauiApplication.Messages;

public record RecipeEditMessage
{
    public required Guid RecipeId { get; init; }
}
