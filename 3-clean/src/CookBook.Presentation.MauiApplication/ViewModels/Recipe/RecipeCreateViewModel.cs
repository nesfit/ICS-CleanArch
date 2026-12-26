using CookBook.Application.Recipes.Models;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Recipes.Commands;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes.ValueObjects;
using MediatR;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class RecipeCreateViewModel(
    IMediator mediator,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : RecipeFormBaseViewModel(mediator, navigationService, messengerService)
{
    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();
        await LoadIngredientsAsync();
    }
    
    [RelayCommand]
    private async Task AddNewIngredientToRecipeAsync()
    {
        if (!await ValidateNewIngredientAsync())
            return;
        
        Recipe.Ingredients.Add(IngredientAmountNew);
        OnPropertyChanged(nameof(Recipe));
        
        await ValidateRecipeAsync();
        
        IngredientAmountNew = RecipeIngredientListModel.Empty;
        SelectedNewIngredient = null;
    }
    
    [RelayCommand]
    private async Task RemoveIngredient(RecipeIngredientListModel model)
    {
        Recipe.Ingredients.Remove(model);
        OnPropertyChanged(nameof(Recipe));
        await ValidateRecipeAsync();
        
        MessengerService.Send(new RecipeIngredientDeleteMessage());
    }

    [RelayCommand]
    private async Task UpdateIngredient(RecipeIngredientListModel? model)
    {
        if (model is not null)
        {
            await ValidateExistingIngredientAsync(model);
        }
    }
    
    [RelayCommand]
    private async Task SaveRecipeAsync()
    {
        if (!await ValidateRecipeAsync())
            return;

        var imageUrl = TryCreateImageUrl();
        var ingredients = MapIngredients();

        var request = new RecipeCreateRequest(
            RecipeName.CreateObject(Recipe.Name).Value,
            Recipe.Description,
            imageUrl,
            RecipeDuration.CreateObject(Recipe.Duration).Value,
            Recipe.RecipeType,
            ingredients);

        var result = await Mediator.Send(new CreateRecipeCommand(request));
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }

        MessengerService.Send(new RecipeEditMessage { RecipeId = result.Value });

        NavigationService.SendBackButtonPressed();
    }
    
    
    private List<RecipeCreateIngredientRequest>? MapIngredients()
    {
        if (Recipe.Ingredients.Count == 0)
            return null;
        
        return Recipe.Ingredients.Select(ingredient => new RecipeCreateIngredientRequest(
            new IngredientId(ingredient.IngredientId),
            IngredientAmount.CreateObject(ingredient.Amount).Value,
            ingredient.Unit)).ToList();
    }
}
