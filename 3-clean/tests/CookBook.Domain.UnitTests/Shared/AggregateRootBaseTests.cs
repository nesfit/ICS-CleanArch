using CookBook.Common.Tests;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Domain.Tests.Shared;

public class AggregateRootBaseTests
{
    [Fact]
    public void Clearing_DomainEvents_Should_Remove_All_Events()
    {
        // Arrange
        var recipe = RecipeTestData.CreateRecipe();
        recipe.UpdateName(RecipeName.CreateObject("New").Value);
        recipe.UpdateDescription("New description");
        recipe.Delete();

        Assert.NotEmpty(recipe.GetDomainEvents());

        // Act
        recipe.ClearDomainEvents();

        // Assert
        Assert.Empty(recipe.GetDomainEvents());
    }
    
    [Fact]
    public void Clearing_DomainEvents_On_Empty_Collection_Should_Not_Throw()
    {
        var recipe = RecipeTestData.CreateRecipe();

        recipe.ClearDomainEvents();

        Assert.Empty(recipe.GetDomainEvents());
    }
}
