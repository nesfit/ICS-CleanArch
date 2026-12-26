using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class IngredientCreateViewModel(
    ServiceRunner<IngredientService> ingredientService,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : IngredientFormBaseViewModel(navigationService, messengerService)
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

        var result = await ingredientService.RunAsync(service => service.CreateAsync(request));
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }
        
        MessengerService.Send(new IngredientEditMessage { IngredientId = result.Value });

        await NavigationService.GoBackAsync();
    }
}
