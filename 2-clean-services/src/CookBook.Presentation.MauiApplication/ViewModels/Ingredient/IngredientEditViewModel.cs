using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class IngredientEditViewModel(
    ServiceRunner<IngredientService> ingredientService,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : IngredientFormBaseViewModel(navigationService, messengerService), IQueryAttributable
{
    private IngredientResponse? _ingredientResponse;

    public Guid Id { get; set; } = Guid.Empty;

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(nameof(Id), out var value) && value is Guid id)
            Id = id;
    }

    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();

        if (Id == Guid.Empty)
        {
            return;
        }

        var result = await ingredientService.RunAsync(service => service.GetDetailAsync(Id));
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

        var result = await ingredientService.RunAsync(service => service.UpdateAsync(request));
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }

        MessengerService.Send(new IngredientEditMessage { IngredientId = Id });

        await NavigationService.GoBackAsync();
    }
}
