using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.ViewModels;

[QueryProperty(nameof(Id), nameof(Id))]
public partial class IngredientEditViewModel(
    IngredientService ingredientService,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : IngredientFormBaseViewModel(navigationService, messengerService)
{
    private IngredientResponse? _ingredientResponse;

    public Guid Id { get; set; } = Guid.Empty;

    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();

        if (Id == Guid.Empty)
        {
            return;
        }

        var result = await ingredientService.GetDetailAsync(Id);
        if (result.IsSuccess)
        {
            _ingredientResponse = result.Value;
            Ingredient = new IngredientFormModel(_ingredientResponse!);
        }
    }

    [RelayCommand]
    private void CancelChanges()
    {
        if (_ingredientResponse is not null)
        {
            Ingredient = new IngredientFormModel(_ingredientResponse);
        }
    }
    
    [RelayCommand]
    private async Task SaveAsync()
    {
        if (!await ValidateIngredientAsync())
            return;

        var imageUrl = TryCreateImageUrl();

        var request = new IngredientUpdateRequest(
            Id,
            Ingredient.Name,
            Ingredient.Description,
            imageUrl);

        var result = await ingredientService.UpdateAsync(request);
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }

        MessengerService.Send(new IngredientEditMessage { IngredientId = Id });

        NavigationService.SendBackButtonPressed();
    }
}
