using CookBook.Application.Ingredients;
using CookBook.Application.Recipes.Models;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CommunityToolkit.Mvvm.Input;
using CookBook.Application.Recipes;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class RecipeCreateViewModel(
    ServiceRunner<RecipeService> recipeService,
    ServiceRunner<IngredientService> ingredientService,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : RecipeFormBaseViewModel(ingredientService, navigationService, messengerService)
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

        var result = await recipeService.RunAsync(service => service.CreateAsync(request));
        if (result.IsFailure)
        {
            await alertService.DisplayErrorAsync(result.Error);
            return;
        }

        MessengerService.Send(new RecipeEditMessage { RecipeId = result.Value });

        await NavigationService.GoBackAsync();
    }
    
    
    private List<RecipeCreateIngredientRequest>? MapIngredients()
    {
        if (Recipe.Ingredients.Count == 0)
            return null;
        
        return Recipe.Ingredients.Select(ingredient => new RecipeCreateIngredientRequest(
            ingredient.IngredientId,
            IngredientAmount.CreateObject(ingredient.Amount).Value,
            ingredient.Unit)).ToList();
    }
}
