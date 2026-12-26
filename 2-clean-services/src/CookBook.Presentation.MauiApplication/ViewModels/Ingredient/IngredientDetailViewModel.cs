using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using CookBook.Application.Ingredients;
using CookBook.Application.Ingredients.Models;
using CookBook.Application.Recipes.Models;
using CookBook.Application.Recipes;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Resources.Texts;
using CookBook.Presentation.MauiApplication.Services;
using CookBook.Presentation.MauiApplication.Services.Interfaces;

namespace CookBook.Presentation.MauiApplication.ViewModels;

public partial class IngredientDetailViewModel(
    ServiceRunner<RecipeService> recipeService,
    ServiceRunner<IngredientService> ingredientService,
    INavigationService navigationService,
    IMessengerService messengerService,
    IAlertService alertService)
    : ViewModelBase(messengerService), IQueryAttributable, IRecipient<IngredientEditMessage>
{
    [ObservableProperty]
    public partial Guid Id { get; set; }

    [ObservableProperty]
    public partial IngredientResponse? Ingredient { get; set; }
    
    [ObservableProperty]
    public partial ObservableCollection<RecipeListResponse> RecipesUsingIngredient { get; set; } = [];

    public void ApplyQueryAttributes(IDictionary<string, object> query)
    {
        if (query.TryGetValue(nameof(Id), out var value) && value is Guid id)
            Id = id;
    }

    protected override async Task LoadDataAsync()
    {
        await base.LoadDataAsync();

        var result = await ingredientService.RunAsync(service => service.GetDetailAsync(Id));
        if (!result.IsSuccess)
        {
            return;
        }

        Ingredient = result.Value;
        
        var recipeResult = await recipeService.RunAsync(service => service.GetListByIngredientIdAsync(Id));
        if (recipeResult.IsSuccess)
        {
            RecipesUsingIngredient.Clear();
            foreach (var item in recipeResult.Value)
            {
                RecipesUsingIngredient.Add(item);
            }
        }
    }

    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Ingredient is not null)
        {
            var result = await ingredientService.RunAsync(service => service.DeleteAsync(Id));
            if (!result.IsSuccess)
            {
                await alertService.DisplayAsync(IngredientDetailViewModelTexts.DeleteError_Alert_Title, IngredientDetailViewModelTexts.DeleteError_Alert_Message);
                return;
            }
            MessengerService.Send(new IngredientDeleteMessage());
            await navigationService.GoBackAsync();
        }
    }

    [RelayCommand]
    private async Task GoToEditAsync()
    {
        await navigationService.GoToAsync(NavigationService.IngredientEditRouteRelative,
            new Dictionary<string, object?> { [nameof(IngredientEditViewModel.Id)] = Id });
    }

    [RelayCommand]
    private async Task GoToRecipeDetailAsync(Guid id)
        => await navigationService.GoToAsync($"{NavigationService.RecipeListRouteAbsolute}{NavigationService.RecipeDetailRouteRelative}",
            new Dictionary<string, object?>
            {
                [nameof(RecipeDetailViewModel.Id)] = id
            }
        );

    public void Receive(IngredientEditMessage message)
    {
        if (message.IngredientId == Id)
        {
            ForceDataRefreshOnNextAppearing();
        }
    }

    async partial void OnIdChanged(Guid value)
    {
        try
        {
            await LoadDataAsync();
        }
        catch (Exception)
        {
            // ignored
        }
    }
}
