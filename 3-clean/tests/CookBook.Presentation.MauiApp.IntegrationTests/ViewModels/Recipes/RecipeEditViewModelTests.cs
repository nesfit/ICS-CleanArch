using CookBook.Common.Tests;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.Errors;
using CookBook.Presentation.MauiApp.IntegrationTests.MockedServices;
using CookBook.Presentation.MauiApplication.Extensions;
using CookBook.Presentation.MauiApplication.Messages;
using CookBook.Presentation.MauiApplication.Services.Interfaces;
using CookBook.Presentation.MauiApplication.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace CookBook.Presentation.MauiApp.IntegrationTests.ViewModels.Recipes;

public class RecipeEditViewModelTests : MauiTestsBase
{
    [Fact]
    public async Task LoadDataAsync_Should_Load_Recipe_For_Edit()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithSingleIngredient;
            vm.Id = actual.Id;

            await vm.OnAppearingAsync();

            Assert.NotNull(vm.Recipe);
            Assert.Equal(actual.Name, vm.Recipe!.Name);
            Assert.NotEmpty(vm.Recipe.Ingredients);
        });
    }

    [Fact]
    public async Task AddNewIngredientCommand_Should_Add_Pending_Ingredient_And_Send_Add_Message()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithSingleIngredient;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            vm.SelectedNewIngredient = vm.Ingredients.Single(x => x.Id.Value == Ingredients.Lemon.Id.Value);
            vm.IngredientAmountNew.Amount = 12;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;

            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            Assert.Equal(2, vm.Recipe.Ingredients.Count);
            var added = vm.Recipe.Ingredients.Single(x => x.IngredientId == Ingredients.Lemon.Id.Value);
            Assert.Equal(Guid.Empty, added.RecipeIngredientId);
            Assert.Equal(Ingredients.Lemon.Name, added.IngredientName);
            Assert.Equal(12, added.Amount);
            Assert.Equal(MeasurementUnit.Pieces, added.Unit);
            Assert.Equal(Guid.Empty, vm.IngredientAmountNew.IngredientId);
            Assert.Equal(0, vm.IngredientAmountNew.Amount);
            Assert.Equal(MeasurementUnit.None, vm.IngredientAmountNew.Unit);
            Assert.Null(vm.SelectedNewIngredient);
            Assert.Contains(messenger.SentMessages, message => message is RecipeIngredientAddMessage);
        });
    }

    [Fact]
    public async Task AddNewIngredientCommand_Should_Not_Add_When_Ingredient_Is_Not_Selected()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithSingleIngredient;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            vm.IngredientAmountNew.Amount = 12;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;

            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            Assert.Single(vm.Recipe.Ingredients);
            Assert.Empty(messenger.SentMessages);
        });
    }

    [Fact]
    public async Task UpdateIngredientCommand_Should_Update_Pending_Add_Request_For_Tracked_Ingredient()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithSingleIngredient;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            vm.SelectedNewIngredient = vm.Ingredients.Single(x => x.Id.Value == Ingredients.Lemon.Id.Value);
            vm.IngredientAmountNew.Amount = 12;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;

            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            var added = vm.Recipe.Ingredients.Single(x => x.IngredientId == Ingredients.Lemon.Id.Value);
            added.Amount = 25;
            added.Unit = MeasurementUnit.Ml;

            vm.UpdateIngredientCommand.Execute(added);

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var saved = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            var persistedAdded = saved.Ingredients.Single(x => x.IngredientId == Ingredients.Lemon.Id);

            Assert.Equal(25, persistedAdded.Amount.Value);
            Assert.Equal(MeasurementUnit.Ml, persistedAdded.Unit);
            Assert.Contains(messenger.SentMessages, message => message is RecipeIngredientEditMessage);
        });
    }

    [Fact]
    public async Task UpdateIngredientCommand_Should_Queue_Update_For_Persisted_Ingredient()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithSingleIngredient;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            var model = vm.Recipe.Ingredients.Single();
            model.Amount = 250;
            model.Unit = MeasurementUnit.Pieces;

            vm.UpdateIngredientCommand.Execute(model);

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var saved = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            var persisted = saved.Ingredients.Single();

            Assert.Equal(250, persisted.Amount.Value);
            Assert.Equal(MeasurementUnit.Pieces, persisted.Unit);
        });
    }

    [Fact]
    public async Task UpdateIngredientCommand_Should_Ignore_Removed_Ingredient()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithTwoIngredients;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            var water = vm.Recipe.Ingredients.Single(x => x.IngredientId == Ingredients.Water.Id.Value);
            await vm.RemoveIngredientCommand.ExecuteAsync(water);

            water.Amount = 999;
            water.Unit = MeasurementUnit.Pieces;
            vm.UpdateIngredientCommand.Execute(water);

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var saved = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            Assert.Single(saved.Ingredients);
            var remaining = saved.Ingredients.Single();
            Assert.Equal(Ingredients.Lemon.Id.Value, remaining.IngredientId.Value);
            Assert.Equal(1, remaining.Amount.Value);
            Assert.Equal(MeasurementUnit.Pieces, remaining.Unit);
        });
    }

    [Fact]
    public async Task RemoveIngredientCommand_Should_Remove_Pending_Add_And_Send_Delete_Message()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithSingleIngredient;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            vm.SelectedNewIngredient = vm.Ingredients.Single(x => x.Id.Value == Ingredients.Lemon.Id.Value);
            vm.IngredientAmountNew.Amount = 12;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;

            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            var added = vm.Recipe.Ingredients.Single(x => x.IngredientId == Ingredients.Lemon.Id.Value);

            await vm.RemoveIngredientCommand.ExecuteAsync(added);

            Assert.Single(vm.Recipe.Ingredients);
            Assert.Contains(messenger.SentMessages, message => message is RecipeIngredientDeleteMessage);

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var saved = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            Assert.Single(saved.Ingredients);
            Assert.Equal(Ingredients.Water.Id.Value, saved.Ingredients.Single().IngredientId.Value);
        });
    }

    [Fact]
    public async Task RemoveIngredientCommand_Should_Track_Persisted_Ingredient_Removal_And_Cancel_Pending_Update()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithTwoIngredients;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            var water = vm.Recipe.Ingredients.Single(x => x.IngredientId == Ingredients.Water.Id.Value);
            water.Amount = 777;
            water.Unit = MeasurementUnit.Pieces;
            vm.UpdateIngredientCommand.Execute(water);

            await vm.RemoveIngredientCommand.ExecuteAsync(water);

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var saved = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            Assert.Single(saved.Ingredients);
            var remaining = saved.Ingredients.Single();
            Assert.Equal(Ingredients.Lemon.Id.Value, remaining.IngredientId.Value);
            Assert.Equal(1, remaining.Amount.Value);
            Assert.Equal(MeasurementUnit.Pieces, remaining.Unit);
        });
    }

    [Fact]
    public async Task SaveRecipeCommand_Should_Apply_Pending_Ingredient_Changes()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithTwoIngredients;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            var water = vm.Recipe.Ingredients.Single(x => x.IngredientId == Ingredients.Water.Id.Value);
            var lemon = vm.Recipe.Ingredients.Single(x => x.IngredientId == Ingredients.Lemon.Id.Value);

            await vm.RemoveIngredientCommand.ExecuteAsync(water);

            vm.SelectedNewIngredient = vm.Ingredients.Single(x => x.Id.Value == Ingredients.Unused.Id.Value);
            vm.IngredientAmountNew.Amount = 5;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;
            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            lemon.Amount = 333;
            lemon.Unit = MeasurementUnit.Ml;
            vm.UpdateIngredientCommand.Execute(lemon);

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var saved = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            Assert.True(navigation.BackNavigationCalled);
            Assert.Equal(2, saved.Ingredients.Count);
            Assert.DoesNotContain(saved.Ingredients, x => x.IngredientId.Value == Ingredients.Water.Id.Value);

            var persistedLemon = saved.Ingredients.Single(x => x.IngredientId.Value == Ingredients.Lemon.Id.Value);
            Assert.Equal(333, persistedLemon.Amount.Value);
            Assert.Equal(MeasurementUnit.Ml, persistedLemon.Unit);

            var persistedNewIngredient = saved.Ingredients.Single(x => x.IngredientId.Value == Ingredients.Unused.Id.Value);
            Assert.Equal(5, persistedNewIngredient.Amount.Value);
            Assert.Equal(MeasurementUnit.Pieces, persistedNewIngredient.Unit);
        });
    }

    [Fact]
    public async Task SaveRecipeCommand_Should_Not_Save_When_Pending_Addition_Fails()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithMaximumIngredients;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            vm.SelectedNewIngredient = vm.Ingredients.Single(x => x.Id.Value == Ingredients.Lemon.Id.Value);
            vm.IngredientAmountNew.Amount = 1;
            vm.IngredientAmountNew.Unit = MeasurementUnit.Pieces;

            await vm.AddNewIngredientToRecipeCommand.ExecuteAsync(null);

            var before = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var after = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .Include(r => r.Ingredients)
                .SingleAsync(r => r.Id == vm.Id);

            Assert.False(navigation.BackNavigationCalled);
            Assert.Equal(before.Ingredients.Count, after.Ingredients.Count);
            Assert.DoesNotContain(after.Ingredients, x => x.IngredientId.Value == Ingredients.Lemon.Id.Value && x.Amount.Value == 1);
        });
    }

    [Fact]
    public async Task SaveRecipeCommand_Should_Update_Recipe_And_Navigate_Back()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var actual = Recipes.WithSingleIngredient;

            vm.Id = actual.Id;
            await vm.OnAppearingAsync();

            vm.Recipe.Name = "updated recipe name";
            vm.Recipe.Description = "updated recipe description";
            vm.Recipe.Duration = TimeSpan.FromMinutes(45);
            vm.Recipe.RecipeType = RecipeType.Dessert;

            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var updated = await GetDbContext(sp).Recipes
                .AsNoTracking()
                .SingleAsync(r => r.Id == vm.Id);

            Assert.Equal("updated recipe name", updated.Name);
            Assert.Equal("updated recipe description", updated.Description);
            Assert.Equal(TimeSpan.FromMinutes(45), updated.Duration);
            Assert.Equal(RecipeType.Dessert, updated.Type);
            Assert.True(navigation.BackNavigationCalled);
        });
    }
    
    [Fact]
    public async Task SaveRecipeCommand_Should_Not_Save_When_Invalid()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            vm.Id = Recipes.WithSingleIngredient.Id;

            await vm.OnAppearingAsync();

            vm.Recipe.Name = string.Empty;

            var db = GetDbContext(sp);
            var before = db.Recipes.Single(i => i.Id == vm.Id).Name;

            // Act
            await vm.SaveRecipeCommand.ExecuteAsync(null);

            var after = db.Recipes.Single(i => i.Id == vm.Id).Name;

            // Assert unchanged
            Assert.Equal(before, after);
        });
    }

    [Fact]
    public async Task SaveRecipeCommand_Should_Show_Error_And_Stay_Open_When_Recipe_Was_Deleted()
    {
        await ExecuteScopeAsync(async sp =>
        {
            var navigation = (TestNavigationService)sp.GetRequiredService<INavigationService>();
            var messenger = (TestMessengerService)sp.GetRequiredService<IMessengerService>();
            var alert = (TestAlertService)sp.GetRequiredService<IAlertService>();
            var vm = sp.GetRequiredService<RecipeEditViewModel>();
            var recipeId = Recipes.WithSingleIngredient.Id;
            vm.Id = recipeId;

            await vm.OnAppearingAsync();
            vm.Recipe.Name = "updated recipe name";

            await GetDbContext(sp).Recipes.Where(r => r.Id == recipeId).ExecuteDeleteAsync();

            // Act
            await vm.SaveRecipeCommand.ExecuteAsync(null);

            Assert.Equal(RecipeErrors.RecipeNotFoundError(recipeId).ToLocalizedMessage(), alert.Message);
            Assert.Empty(messenger.SentMessages);
            Assert.False(navigation.BackNavigationCalled);
        });
    }
}
