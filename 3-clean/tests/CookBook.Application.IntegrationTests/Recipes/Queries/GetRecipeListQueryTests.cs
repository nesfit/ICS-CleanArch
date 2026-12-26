using CookBook.Application.IntegrationTests.Infrastructure;
using CookBook.Application.Recipes;
using CookBook.Application.Recipes.Models;
using CookBook.Application.Recipes.Queries;
using CookBook.Application.Shared;
using CookBook.Common.Tests;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using Gridify;

namespace CookBook.Application.IntegrationTests.Recipes.Queries;

public class GetRecipeListQueryTests : BaseIntegrationTest
{
    [Fact]
    public async Task Get_Recipe_List_Query_With_Name_Filter_Recipe_Returns_Three_Matching_Results()
    {
        // Arrange
        var filter = new RecipeFilter { Name = "recipe" };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(3, result.Value.Data.Count());
    }
    
    [Fact]
    public async Task Get_Recipe_List_Query_With_Name_Filter_Ingredients_Returns_Two_Matching_Results()
    {
        // Arrange
        var filter = new RecipeFilter { Name = "ingredients" };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Data.Count());
    }
    
    [Fact]
    public async Task Get_Recipe_List_Query_With_Name_Filter_Minimalistic_Returns_One_Matching_Result()
    {
        // Arrange
        var filter = new RecipeFilter { Name = "MINIMALISTIC" };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Data);
    }
    
    [Fact]
    public async Task Get_Recipe_List_Query_With_Unknown_Name_Returns_No_Results()
    {
        // Arrange
        var filter = new RecipeFilter { Name = "missing" };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Empty(result.Value.Data);
    }
    
    
    [Fact]
    public async Task Get_Recipe_List_Query_With_Caffe_Type_Filter_Returns_One_Matching_Result()
    {
        // Arrange
        var filter = new RecipeFilter { RecipeType = RecipeType.Caffe };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Data);
    }
    
    [Fact]
    public async Task Get_Recipe_List_Query_With_Soup_Type_Filter_Returns_Two_Matching_Results()
    {
        // Arrange
        var filter = new RecipeFilter { RecipeType = RecipeType.Soup };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Data.Count());
    }
    
    [Fact]
    public async Task Get_Recipe_List_Query_With_Minimum_Duration_30_Minutes_Returns_Two_Matching_Results()
    {
        // Arrange
        var filter = new RecipeFilter { MinimalDuration = TimeSpan.FromMinutes(30) };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Data.Count());
    }
    
    [Fact]
    public async Task Get_Recipe_List_Query_With_Minimum_Duration_31_Minutes_Returns_One_Matching_Result()
    {
        // Arrange
        var filter = new RecipeFilter { MinimalDuration = TimeSpan.FromMinutes(31) };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Data);
    }
    [Fact]
    public async Task Get_Recipe_List_Query_With_Maximum_Duration_3_Minutes_Returns_One_Matching_Result()
    {
        // Arrange
        var filter = new RecipeFilter { MaximalDuration = TimeSpan.FromMinutes(3) };
        var paging = new PagingOptions();
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Single(result.Value.Data);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_Name_Ascending_Returns_Monotonic_CaseInsensitive_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.Name, IsSortAscending = true };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        AssertMonotonic(items, (prev, current) =>
            string.Compare(prev.Name, current.Name, StringComparison.OrdinalIgnoreCase) <= 0);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_Name_Descending_Returns_Monotonic_CaseInsensitive_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.Name, IsSortAscending = false };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        AssertMonotonic(items, (prev, current) =>
            string.Compare(prev.Name, current.Name, StringComparison.OrdinalIgnoreCase) >= 0);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_Type_Ascending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.Type, IsSortAscending = true };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            recipesById[prev.Id].Type.CompareTo(recipesById[current.Id].Type) <= 0);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_Type_Descending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.Type, IsSortAscending = false };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            recipesById[prev.Id].Type.CompareTo(recipesById[current.Id].Type) >= 0);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_Duration_Ascending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.Duration, IsSortAscending = true };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            recipesById[prev.Id].Duration <= recipesById[current.Id].Duration);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_Duration_Descending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.Duration, IsSortAscending = false };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            recipesById[prev.Id].Duration >= recipesById[current.Id].Duration);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_CreatedAt_Ascending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.CreatedAt, IsSortAscending = true };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            recipesById[prev.Id].CreatedAt <= recipesById[current.Id].CreatedAt);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_CreatedAt_Descending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.CreatedAt, IsSortAscending = false };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            recipesById[prev.Id].CreatedAt >= recipesById[current.Id].CreatedAt);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_ModifiedAt_Ascending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.ModifiedAt, IsSortAscending = true };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            Nullable.Compare(recipesById[prev.Id].ModifiedAt, recipesById[current.Id].ModifiedAt) <= 0);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Sort_By_ModifiedAt_Descending_Returns_Monotonic_Order()
    {
        // Arrange
        var filter = new RecipeFilter { SortParameter = RecipeSortParameter.ModifiedAt, IsSortAscending = false };
        var paging = new PagingOptions { PageSize = 100 };
        var query = new GetRecipeListQuery(filter.ToGridifyQuery(paging));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        var items = result.Value.Data.ToList();
        var recipesById = Recipes.All.ToDictionary(r => r.Id);
        AssertMonotonic(items, (prev, current) =>
            Nullable.Compare(recipesById[prev.Id].ModifiedAt, recipesById[current.Id].ModifiedAt) >= 0);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Unknown_Sort_Parameter_Falls_Back_To_Name_Ascending()
    {
        // Arrange
        var fallbackFilter = new RecipeFilter { SortParameter = (RecipeSortParameter)999, IsSortAscending = false };
        var fallbackPaging = new PagingOptions { PageSize = 100 };
        var fallbackQuery = new GetRecipeListQuery(fallbackFilter.ToGridifyQuery(fallbackPaging));

        var explicitNameAscFilter = new RecipeFilter { SortParameter = RecipeSortParameter.Name, IsSortAscending = true };
        var explicitNameAscPaging = new PagingOptions { PageSize = 100 };
        var explicitNameAscQuery = new GetRecipeListQuery(explicitNameAscFilter.ToGridifyQuery(explicitNameAscPaging));

        // Act
        var fallbackResult = await Mediator.Send(fallbackQuery);
        var explicitNameAscResult = await Mediator.Send(explicitNameAscQuery);

        // Assert
        Assert.True(fallbackResult.IsSuccess);
        Assert.True(explicitNameAscResult.IsSuccess);
        Assert.Equal(
            explicitNameAscResult.Value.Data.Select(i => i.Id).ToList(),
            fallbackResult.Value.Data.Select(i => i.Id).ToList());
    }

    [Theory]
    [InlineData("Soup, hot")]
    [InlineData("(Soup)")]
    [InlineData("Soup | broth")]
    [InlineData(@"Soup \ broth")]
    [InlineData("Soup/ice")]
    public async Task Get_Recipe_List_Query_With_Special_Characters_In_Name_Finds_Only_That_Recipe(string name)
    {
        // Arrange
        var ingredient = new RecipeIngredientData(Ingredients.Lemon.Id, IngredientAmount.CreateObject(1).Value, MeasurementUnit.Pieces);
        DbContext.Add(RecipeTestData.CreateRecipe(name, ingredients: [ingredient]));
        await DbContext.SaveChangesAsync();
        var query = new GetRecipeListQuery(new RecipeFilter { Name = name.ToUpper() }.ToGridifyQuery(new PagingOptions()));

        // Act
        var result = await Mediator.Send(query);

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(name, Assert.Single(result.Value.Data).Name.Value);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Empty_Query_Returns_First_Page_Sorted_By_Name()
    {
        // Act
        var result = await Mediator.Send(new GetRecipeListQuery(new GridifyQuery()));

        // Assert
        Assert.True(result.IsSuccess);
        Assert.Equal(Recipes.All.Count, result.Value.Count);
        AssertMonotonic(result.Value.Data.ToList(), (prev, current) =>
            string.Compare(prev.Name, current.Name, StringComparison.OrdinalIgnoreCase) <= 0);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_With_Unknown_Field_Returns_Failure_Without_Query_To_Database()
    {
        // Act
        var result = await Mediator.Send(new GetRecipeListQuery(new GridifyQuery { Filter = "Unknown=1" }));

        // Assert
        Assert.True(result.IsFailure);
        Assert.Equal("QueryErrors.InvalidQueryError", result.Error.Code);
        Assert.Equal(0, QueryCounter.Count);
    }

    [Fact]
    public async Task Get_Recipe_List_Query_Loads_Page_And_Count_By_Two_Queries_Without_Tracking()
    {
        // Act
        await Mediator.Send(new GetRecipeListQuery(new GridifyQuery(1, 2, "")));

        // Assert
        Assert.Equal(2, QueryCounter.Count);
        Assert.Empty(DbContext.ChangeTracker.Entries());
    }

    private static void AssertMonotonic(
        IReadOnlyList<RecipeListResponse> items,
        Func<RecipeListResponse, RecipeListResponse, bool> isOrdered)
    {
        for (var i = 1; i < items.Count; i++)
        {
            Assert.True(isOrdered(items[i - 1], items[i]));
        }
    }
}
