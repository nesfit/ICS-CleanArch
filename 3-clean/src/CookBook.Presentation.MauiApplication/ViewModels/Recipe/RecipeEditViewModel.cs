using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Recipes.Commands;
using CookBook.Application.Recipes.Models;
using CookBook.Application.Recipes.Queries;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using MediatR;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class RecipeEditViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : RecipeFormBaseViewModel(mediator, navigationService, messengerService), IQueryAttributable
{
    private RecipeResponse? _recipeResponse;
    
    private readonly List<RecipeIngredientListModel> _pendingAddedIngredients = [];
    private readonly List<RecipeIngredientListModel> _pendingUpdatedIngredients = [];
    private readonly List<Guid> _pendingRemovedIngredientIds = [];

    public RecipeId Id { get; set; } = new(Guid.Empty);
    
    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(nameof(Id), out var value) && value is RecipeId id)
            Id = id;
    }

    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();

        _pendingAddedIngredients.Clear();
        _pendingUpdatedIngredients.Clear();
        _pendingRemovedIngredientIds.Clear();

        if (Id.Value != Guid.Empty)
        {
            var result = (await Mediator.Send(new GetRecipeDetailQuery(Id)));
            if (result.IsSuccess)
            {
                _recipeResponse = result.Value;
                Recipe = new RecipeFormModel(_recipeResponse);
            }
        }

        await LoadIngredientsAsync();
    }

    [RelayCommand]
    private async Task AddNewIngredientToRecipeAsync()
    {
        if (IngredientAmountNew.IngredientId == Guid.Empty)
            return;
        
        if (!await ValidateNewIngredientAsync())
            return;

        var ingredientAmountResult = IngredientAmount.CreateObject(IngredientAmountNew.Amount);
        if (ingredientAmountResult.IsFailure)
            return;

        var model = new RecipeIngredientListModel
        {
            RecipeIngredientId = Guid.Empty,
            IngredientId = IngredientAmountNew.IngredientId,
            IngredientName = IngredientAmountNew.IngredientName,
            IngredientImageUrl = IngredientAmountNew.IngredientImageUrl,
            Amount = IngredientAmountNew.Amount,
            Unit = IngredientAmountNew.Unit
        };

        Recipe.Ingredients.Add(model);
        OnPropertyChanged(nameof(Recipe));
        await ValidateRecipeAsync();

        _pendingAddedIngredients.Add(model);

        IngredientAmountNew = RecipeIngredientListModel.Empty;
        SelectedNewIngredient = null;

        MessengerService.Send(new RecipeIngredientAddMessage());
    }
    
    [RelayCommand]
    private async Task UpdateIngredientAsync(RecipeIngredientListModel? model)
    {
        if (model is null)
            return;

        var pendingAdd = _pendingAddedIngredients.FirstOrDefault(x => ReferenceEquals(x, model));
        if (pendingAdd is not null)
        {
            MessengerService.Send(new RecipeIngredientEditMessage());
            return;
        }

        if (model.RecipeIngredientId == Guid.Empty || _pendingRemovedIngredientIds.Contains(model.RecipeIngredientId))
            return;
        
        if (!await ValidateExistingIngredientAsync(model))
            return;

        var ingredientAmountResult = IngredientAmount.CreateObject(model.Amount);
        if (ingredientAmountResult.IsFailure)
            return;
        
        var existingUpdateIndex = _pendingUpdatedIngredients.FindIndex(x => x.RecipeIngredientId == model.RecipeIngredientId);
        if (existingUpdateIndex >= 0)
        {
            _pendingUpdatedIngredients[existingUpdateIndex] = model;
        }
        else
        {
            _pendingUpdatedIngredients.Add(model);
        }
        MessengerService.Send(new RecipeIngredientEditMessage());
    }
    
    [RelayCommand]
    private async Task RemoveIngredientAsync(RecipeIngredientListModel model)
    {
        Recipe.Ingredients.Remove(model);
        OnPropertyChanged(nameof(Recipe));
        await ValidateRecipeAsync();

        var pendingAdd = _pendingAddedIngredients.FirstOrDefault(x => ReferenceEquals(x, model));
        if (pendingAdd is not null)
        {
            _pendingAddedIngredients.Remove(pendingAdd);
            MessengerService.Send(new RecipeIngredientDeleteMessage());
            return;
        }

        if (model.RecipeIngredientId == Guid.Empty)
            return;

        _pendingUpdatedIngredients.RemoveAll(x => x.RecipeIngredientId == model.RecipeIngredientId);
        if (!_pendingRemovedIngredientIds.Contains(model.RecipeIngredientId))
        {
            _pendingRemovedIngredientIds.Add(model.RecipeIngredientId);
        }

        MessengerService.Send(new RecipeIngredientDeleteMessage());
    }

    [RelayCommand]
    private async Task SaveRecipeAsync()
    {
        if (!await ValidateRecipeAsync())
            return;

        var imageUrl = TryCreateImageUrl();

        var ingredients = Recipe.Ingredients.Select(x => new RecipeUpdateIngredientRequest(
            new IngredientId(x.IngredientId),
            IngredientAmount.CreateObject(x.Amount).Value,
            x.Unit)).ToList();

        var request = new RecipeUpdateWithIngredientsRequest(
            new RecipeId(Recipe.Id),
            RecipeName.CreateObject(Recipe.Name).Value,
            Recipe.Description,
            imageUrl,
            RecipeDuration.CreateObject(Recipe.Duration).Value,
            Recipe.RecipeType,
            ingredients);
        var updateResult = await Mediator.Send(new UpdateRecipeCommand(request));
        if (updateResult.IsFailure)
        {
            await alertService.DisplayErrorAsync(updateResult.Error);
            return;
        }

        _pendingAddedIngredients.Clear();
        _pendingUpdatedIngredients.Clear();
        _pendingRemovedIngredientIds.Clear();

        MessengerService.Send(new RecipeEditMessage { RecipeId = new RecipeId(Recipe.Id) });

        await NavigationService.GoBackAsync();
    }

    [RelayCommand]
    private void CancelChangesAsync()
    {
        _pendingAddedIngredients.Clear();
        _pendingUpdatedIngredients.Clear();
        _pendingRemovedIngredientIds.Clear();

        if (_recipeResponse is not null)
        {
            Recipe = new RecipeFormModel(_recipeResponse!);
        }
    }
}
