using CookBook.Domain.Recipes.Events;
using MediatR;
using Microsoft.Extensions.Logging;

namespace CookBook.Application.Recipes.EventHandlers;

public sealed class RecipeDescriptionUpdatedEventHandler(ILogger<RecipeDescriptionUpdatedEventHandler> logger)
    : INotificationHandler<RecipeDescriptionUpdatedEvent>
{
    public Task Handle(RecipeDescriptionUpdatedEvent notification, CancellationToken cancellationToken)
    {
        logger.LogInformation($"Recipe Description Updated for recipe {notification.RecipeId} with new description {notification.NewDescription}");
        return Task.CompletedTask;
    }
}
