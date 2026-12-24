using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class IngredientCreateViewModel(
    IngredientService ingredientService,
    INavigationService navigationService,
    IMessengerService messengerService)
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

        await ingredientService.CreateAsync(request);
        
        MessengerService.Send(new IngredientEditMessage{ IngredientId = Ingredient.Id });

        NavigationService.SendBackButtonPressed();
    }
}
