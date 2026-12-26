using System.Net;
using System.Net.Http.Json;
using CookBook.Application.Recipes.Models;
using Gridify;
using CookBook.Domain.Recipes.Enums;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared.ValueObjects;

namespace CookBook.Presentation.WebApi.FunctionalTests.Controllers;

public class RecipeControllerTests : WebApiTestsBase
{
    [Fact]
    public async Task GetById_Returns_Ok_When_Recipe_Exists()
    {
        var seededRecipe = Recipes.WithSingleIngredient;

        var response = await Client.GetAsync($"/recipe/{seededRecipe.Id.Value}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var recipe = await response.Content.ReadFromJsonAsync<RecipeResponse>(Options);
        Assert.NotNull(recipe);
        Assert.Equal(seededRecipe.Id, recipe.Id);
    }

    [Fact]
    public async Task GetById_Returns_NotFound_When_Recipe_Does_Not_Exist()
    {
        var response = await Client.GetAsync($"/recipe/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }
    
    [Fact]
    public async Task GetAllRecipes_Returns_At_Least_One_Recipe()
    {
        var response = await Client.GetAsync("/recipe");
        response.EnsureSuccessStatusCode();
        
        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);
        Assert.NotNull(recipes);
        Assert.NotEmpty(recipes.Data);
    }

    [Fact]
    public async Task GetAllRecipes_Uses_Default_PageSize_When_PageSize_Is_Not_Specified()
    {
        var response = await Client.GetAsync($"/recipe");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        Assert.Equal(Recipes.All.Count, recipes.Data.Count());
    }

    [Fact]
    public async Task GetAllRecipes_Uses_Default_PageSize_When_PageSize_Is_0()
    {
        var response = await Client.GetAsync($"/recipe?PageSize=0");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        Assert.Equal(Recipes.All.Count, recipes.Data.Count());
    }

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(4)]
    public async Task GetAllRecipes_Returns_Specified_Number_Of_Recipes_When_PageSize_Is_Specified(int pageSize)
    {
        var response = await Client.GetAsync($"/recipe?PageSize={pageSize}");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        Assert.Equal(pageSize, recipes.Data.Count());
    }

    [Fact]
    public async Task GetAllRecipes_Returns_Only_Matching_Recipes_When_Name_Is_Specified()
    {
        var seededRecipe = Recipes.WithSingleIngredient;
        var response = await Client.GetAsync($"/recipe?Filter={Uri.EscapeDataString($"Name=*{seededRecipe.Name.Value}")}");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        Assert.NotEmpty(recipes.Data);
        Assert.Contains(recipes.Data, r => r.Name == seededRecipe.Name.Value);
    }

    [Fact]
    public async Task GetAllRecipes_Returns_Matching_Recipes_When_RecipeType_Is_Specified()
    {
        var response = await Client.GetAsync($"/recipe?Filter=RecipeType={nameof(RecipeType.Caffe)}");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        Assert.NotEmpty(recipes.Data);
        Assert.All(recipes.Data, item => Assert.Equal(RecipeType.Caffe, item.RecipeType));
    }

    [Fact]
    public async Task GetAllRecipes_Returns_Only_Recipes_Above_MinimalDuration_When_Filter_Is_Specified()
    {
        var response = await Client.GetAsync($"/recipe?Filter={Uri.EscapeDataString("Duration>=00:30:00")}");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);
        
        Assert.NotNull(recipes);
        Assert.Equal(2, recipes.Data.Count());
    }

    [Fact]
    public async Task GetAllRecipes_Returns_Only_Recipes_At_Or_Below_MaximalDuration_When_Filter_Is_Specified()
    {
        var response = await Client.GetAsync($"/recipe?Filter={Uri.EscapeDataString("Duration<=00:03:00")}");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        Assert.Single(recipes.Data);

    }

    [Fact]
    public async Task GetAllRecipes_Returns_Recipes_In_Name_Order_When_OrderBy_Is_Specified()
    {
        var response = await Client.GetAsync("/recipe?OrderBy=NameIgnoreCase");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        var items = recipes.Data.ToList();
        for (int i = 0; i < items.Count - 1; i++)
        {
            Assert.True(string.Compare(items[i].Name, items[i + 1].Name, StringComparison.OrdinalIgnoreCase) <= 0);
        }
    }
    
    [Fact]
    public async Task GetAllRecipes_Returns_Recipes_In_Name_Order_Reversed_When_OrderBy_Is_Specified()
    {
        var response = await Client.GetAsync("/recipe?OrderBy=NameIgnoreCase%20desc");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);

        Assert.NotNull(recipes);
        var items = recipes.Data.ToList();
        for (int i = 0; i < items.Count - 1; i++)
        {
            Assert.True(string.Compare(items[i].Name, items[i + 1].Name, StringComparison.OrdinalIgnoreCase) >= 0);
        }
    }

    [Theory]
    [InlineData("Filter=Unknown=1")]
    [InlineData("Filter=AverageMark=1")]
    [InlineData("Filter=Name")]
    [InlineData("Filter=RecipeType=Unknown")]
    [InlineData("Filter=Duration=text")]
    [InlineData("Filter=Duration=-00:01:00")]
    [InlineData("Filter=Id=text")]
    [InlineData("Filter=Id=")]
    [InlineData("Filter=Id>7c9e6679-7425-40de-944b-e07fc1f90ae7")]
    [InlineData("Filter=Id=*7c9e")]
    [InlineData("Filter=Duration=")]
    [InlineData("Filter=Duration=*30")]
    [InlineData("Filter=RecipeType=*Sou")]
    [InlineData("Filter=CreatedAt=text")]
    [InlineData("Filter=(Name=a")]
    [InlineData("OrderBy=Unknown")]
    public async Task GetAllRecipes_Returns_BadRequest_When_Query_Is_Not_Valid(string query)
    {
        var response = await Client.GetAsync($"/recipe?{query}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetAllRecipes_Returns_One_Recipe_When_Filtered_By_Id()
    {
        var id = Recipes.WithSingleIngredient.Id.Value;

        var response = await Client.GetAsync($"/recipe?Filter=Id={id}");
        response.EnsureSuccessStatusCode();

        var recipes = await response.Content.ReadFromJsonAsync<Paging<RecipeListResponse>>(Options);
        Assert.NotNull(recipes);
        Assert.Equal(1, recipes.Count);
        Assert.Equal(id, Assert.Single(recipes.Data).Id.Value);
    }

    [Fact]
    public async Task GetListByIngredientId_Returns_Ok_When_Ingredient_Id_Is_Valid()
    {
        var ingredient = Ingredients.Lemon;

        var response = await Client.GetAsync($"/recipe/ingredient/{ingredient.Id.Value}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var recipes = await response.Content.ReadFromJsonAsync<IEnumerable<RecipeListResponse>>(Options);
        Assert.NotNull(recipes);
        Assert.NotEmpty(recipes);
    }

    [Fact]
    public async Task GetListByIngredientId_Returns_NotFound_When_Ingredient_Id_Is_Malformed()
    {
        var response = await Client.GetAsync("/recipe/ingredient/not-a-guid");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetListByIngredientName_Returns_Ok_When_Ingredient_Name_Is_Valid()
    {
        var ingredient = Ingredients.Lemon;

        var response = await Client.GetAsync($"/recipe/ingredient?ingredientNameSubstring={Uri.EscapeDataString(ingredient.Name)}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var recipes = await response.Content.ReadFromJsonAsync<IEnumerable<RecipeListResponse>>(Options);
        Assert.NotNull(recipes);
        Assert.NotEmpty(recipes);
    }

    [Fact]
    public async Task GetListByIngredientName_Returns_BadRequest_When_Query_Is_Missing()
    {
        var response = await Client.GetAsync("/recipe/ingredient");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
    
    [Fact]
    public async Task Create_Returns_Ok_When_Request_Is_Valid()
    {
        var ingredient = Ingredients.Lemon;
        var request = new RecipeCreateRequest(
            Name: RecipeName.CreateObject("new recipe").Value,
            Description: $"new description",
            ImageUrl: ImageUrl.CreateObject($"https://example.com/1234.jpg").Value,
            Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(30)).Value,
            Type: RecipeType.MainDish,
            Ingredients: [
                new RecipeCreateIngredientRequest(
                    ingredient.Id,
                    IngredientAmount.CreateObject(100).Value,
                    MeasurementUnit.Pieces)
            ]);

        var response = await Client.PostAsJsonAsync("/recipe", request, Options);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Create_Returns_BadRequest_When_Ingredients_Are_Missing()
    {
        var request = new RecipeCreateRequest(
            Name: RecipeName.CreateObject("new recipe").Value,
            Description: "description",
            ImageUrl: ImageUrl.CreateObject($"https://example.com/1234.jpg").Value,
            Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(30)).Value,
            Type: RecipeType.MainDish,
            Ingredients: []);

        var response = await Client.PostAsJsonAsync("/recipe", request, Options);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Update_Returns_Ok_When_Request_Is_Valid()
    {
        var seededRecipe = Recipes.WithTwoIngredients;
        var updatedName = RecipeName.CreateObject("updated name").Value;
        
        var response = await Client.PutAsJsonAsync(
            "/recipe",
            new RecipeUpdateWithIngredientsRequest(
                Id: seededRecipe.Id,
                Name: updatedName,
                Description: "updated description",
                ImageUrl: ImageUrl.CreateObject($"https://example.com/1234.jpg").Value,
                Duration: RecipeDuration.CreateObject(TimeSpan.FromMinutes(45)).Value,
                Type: RecipeType.Soup,
                Ingredients: null),
            Options);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Fact]
    public async Task Update_Returns_BadRequest_When_Recipe_Does_Not_Exist()
    {
        var updatedName = RecipeName.CreateObject("update will fail").Value;
        
        var response = await Client.PutAsJsonAsync(
            "/recipe",
            new RecipeUpdateWithIngredientsRequest(
                Id: new RecipeId(Guid.NewGuid()),
                Name: updatedName,
                Description: "description",
                ImageUrl: null,
                Duration: null,
                Type: null,
                Ingredients: null),
            Options);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_Returns_NoContent_When_Recipe_Exists()
    {
        var seededRecipe = Recipes.WithTwoIngredients;

        var response = await Client.DeleteAsync($"/recipe/{seededRecipe.Id.Value}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var deleted = await Client.GetAsync($"/recipe/{seededRecipe.Id.Value}");
        Assert.Equal(HttpStatusCode.NotFound, deleted.StatusCode);
    }

    [Fact]
    public async Task DeleteAsync_Returns_NotFound_When_Recipe_Does_Not_Exist()
    {
        var response = await Client.DeleteAsync($"/recipe/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task AddReview_Returns_Ok_When_Request_Is_Valid()
    {
        var seededRecipe = Recipes.WithTwoIngredients;

        var response = await Client.PostAsJsonAsync(
            $"/recipe/{seededRecipe.Id.Value}/review",
            new AddRecipeReviewRequest(5, "Excellent coffee."),
            Options);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var reviewId = await response.Content.ReadFromJsonAsync<RecipeReviewId>(Options);
        var recipe = await GetRecipeByIdAsync(seededRecipe.Id);
        var review = Assert.Single(recipe.Reviews);
        Assert.Equal(reviewId, review.Id);
        Assert.Equal(5, review.Mark);
        Assert.Equal("Excellent coffee.", review.Description);
        Assert.Equal(5m, recipe.AverageMark);
    }

    [Fact]
    public async Task AddReview_Returns_BadRequest_When_Recipe_Does_Not_Exist()
    {
        var response = await Client.PostAsJsonAsync(
            $"/recipe/{Guid.NewGuid()}/review",
            new AddRecipeReviewRequest(5, "Excellent coffee."),
            Options);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task AddReview_Returns_BadRequest_When_Mark_Is_Invalid()
    {
        var seededRecipe = Recipes.WithTwoIngredients;

        var response = await Client.PostAsJsonAsync(
            $"/recipe/{seededRecipe.Id.Value}/review",
            new AddRecipeReviewRequest(6, "Excellent coffee."),
            Options);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task RemoveReview_Returns_NoContent_When_Review_Exists()
    {
        var seededRecipe = Recipes.WithSingleIngredient;
        var reviewId = seededRecipe.Reviews.First().Id;
        var expectedRemainingReviews = seededRecipe.Reviews.Count - 1;
        var expectedAverageMark = seededRecipe.Reviews
            .Where(review => review.Id != reviewId)
            .Average(review => (decimal)review.Mark);

        var response = await Client.DeleteAsync($"/recipe/{seededRecipe.Id.Value}/review/{reviewId.Value}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var updatedRecipe = await GetRecipeByIdAsync(seededRecipe.Id);
        Assert.Equal(expectedRemainingReviews, updatedRecipe.Reviews.Count);
        Assert.DoesNotContain(updatedRecipe.Reviews, review => review.Id == reviewId);
        Assert.Equal(expectedAverageMark, updatedRecipe.AverageMark);
    }

    [Fact]
    public async Task RemoveReview_Returns_BadRequest_When_Recipe_Does_Not_Exist()
    {
        var response = await Client.DeleteAsync($"/recipe/{Guid.NewGuid()}/review/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    private async Task<RecipeResponse> GetRecipeByIdAsync(RecipeId recipeId)
    {
        var response = await Client.GetAsync($"/recipe/{recipeId.Value}");
        response.EnsureSuccessStatusCode();

        var recipe = await response.Content.ReadFromJsonAsync<RecipeResponse>(Options);
        return recipe!;
    }
}
