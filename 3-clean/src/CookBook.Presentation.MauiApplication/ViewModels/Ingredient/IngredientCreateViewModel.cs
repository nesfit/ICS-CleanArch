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
    ISender sender,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : IngredientFormBaseViewModel(sender, navigationService, messengerService)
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

        var result = await Sender.Send(new CreateIngredientCommand(request));
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }
        
        MessengerService.Send(new IngredientEditMessage { IngredientId = result.Value });

        await NavigationService.GoBackAsync();
    }
}
