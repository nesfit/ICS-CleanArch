using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients.Commands;
using CookBook.Application.Ingredients.Models;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using MediatR;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class IngredientCreateViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : IngredientFormBaseViewModel(mediator, navigationService, messengerService)
{
    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!await ValidateIngredientAsync())
            return;

        var imageUrl = TryCreateImageUrl();

        var request = new IngredientCreateRequest(
            Ingredient.Name,
            Ingredient.Description,
            imageUrl);

        var result = await Mediator.Send(new CreateIngredientCommand(request));
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }
        
        MessengerService.Send(new IngredientEditMessage { IngredientId = result.Value });

        NavigationService.SendBackButtonPressed();
    }
}
