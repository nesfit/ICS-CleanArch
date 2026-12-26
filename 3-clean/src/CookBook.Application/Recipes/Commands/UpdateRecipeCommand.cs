using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.Models;
using CookBook.Domain;
using CookBook.Domain.Ingredients.Errors;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes.Commands;

public record UpdateRecipeCommand(RecipeUpdateWithIngredientsRequest Request) : ICommand<RecipeId>;

internal sealed class UpdateRecipeCommandHandler(
    IRepository<Recipe, RecipeId> recipeRepository,
    IIngredientRepository ingredientRepository)
    : ICommandHandler<UpdateRecipeCommand, RecipeId>
{
    public async Task<Result<RecipeId>> Handle(UpdateRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipeRequest = request.Request;
        var recipe = await recipeRepository.GetByIdAsync(recipeRequest.Id);
        if (recipe is null)
            return Result.Failure<RecipeId>(RecipeErrors.RecipeNotFoundError(recipeRequest.Id));

        if (recipeRequest.Name is not null)
        {
            var result = recipe.UpdateName(recipeRequest.Name);
            if (result.IsFailure)
                return Result.Failure<RecipeId>(result.Error);
        }
        
        if (recipeRequest.Description is not null)
        {
            var result = recipe.UpdateDescription(recipeRequest.Description);
            if (result.IsFailure)
                return Result.Failure<RecipeId>(result.Error);
        }

        // Unlike the other fields, a missing image means that the recipe has no image, so that it can be removed.
        var restResult = recipe.UpdateRest(recipeRequest.ImageUrl, recipeRequest.Duration, recipeRequest.Type);
        if (restResult.IsFailure)
            return Result.Failure<RecipeId>(restResult.Error);

        if (recipeRequest.Ingredients is not null)
        {
            var ingredients = recipeRequest.Ingredients
                .Select(i => new RecipeIngredientData(i.IngredientId, i.Amount, i.Unit))
                .ToList();

            // One query for all ingredients. A query in a loop would be sent once for each of them.
            var missingIds = await ingredientRepository.GetMissingIdsAsync(ingredients.Select(i => i.IngredientId).ToList());
            if (missingIds.Count > 0)
                return Result.Failure<RecipeId>(IngredientErrors.IngredientNotFoundError(missingIds[0]));

            var result = recipe.UpdateIngredients(ingredients);
            if (result.IsFailure)
                return Result.Failure<RecipeId>(result.Error);
        }

        return Result.Success(recipe.Id);
    }
}
