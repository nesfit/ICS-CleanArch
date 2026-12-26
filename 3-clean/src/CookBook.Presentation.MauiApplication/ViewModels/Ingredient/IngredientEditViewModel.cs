using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Ingredients.Commands;
using CookBook.Application.Ingredients.Models;
using CookBook.Application.Ingredients.Queries;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using MediatR;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class IngredientEditViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : IngredientFormBaseViewModel(mediator, navigationService, messengerService), IQueryAttributable
{
    private IngredientResponse? _ingredientResponse;

    public IngredientId Id { get; set; } = new(Guid.Empty);

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(nameof(Id), out var value) && value is IngredientId id)
            Id = id;
    }

    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();

        if (Id.Value == Guid.Empty)
        {
            return;
        }

        var result = (await Mediator.Send(new GetIngredientDetailQuery(Id)));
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

        var result = await Mediator.Send(new UpdateIngredientCommand(request));
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }

        MessengerService.Send(new IngredientEditMessage { IngredientId = Id });

        await NavigationService.GoBackAsync();
    }
}
