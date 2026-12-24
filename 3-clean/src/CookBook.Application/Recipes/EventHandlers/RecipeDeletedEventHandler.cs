using CookBook.Application.ExternalInterfaces;
using CookBook.Domain.Recipes.Events;
using MediatR;

namespace CookBook.Application.Recipes.EventHandlers;

public sealed class RecipeDeletedEventHandler(IEmailSender emailSender)
    : INotificationHandler<RecipeDeletedEvent>
{
    public async Task Handle(RecipeDeletedEvent notification, CancellationToken cancellationToken)
    {
        await emailSender.SendEmailAsync("to@test.com", "from@test.com",
            $"Recipe {notification.RecipeId} was deleted",
            $"Recipe {notification.RecipeId} was deleted.");
    }
}
