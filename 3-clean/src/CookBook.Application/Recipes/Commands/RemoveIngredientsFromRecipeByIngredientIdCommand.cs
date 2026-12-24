using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Domain;
using CookBook.Domain.Ingredients.ValueObjects;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes.Commands;

public record RemoveIngredientsFromRecipeByIngredientIdCommand(RecipeId RecipeId, IngredientId IngredientId) : ICommand;

internal sealed class RemoveIngredientFromRecipeByIngredientIdCommandHandler(IRepository<Recipe, RecipeId > recipeRepository)
    : ICommandHandler<RemoveIngredientsFromRecipeByIngredientIdCommand>
{
    public async Task<Result> Handle(RemoveIngredientsFromRecipeByIngredientIdCommand request, CancellationToken cancellationToken)
    {
        var recipe = await recipeRepository.GetByIdAsync(request.RecipeId);
        if (recipe is null)
        {
            return Result.Failure(RecipeErrors.RecipeNotFoundError(request.RecipeId));
        }
        
        var result = recipe.RemoveIngredientsByIngredientId(request.IngredientId);
        if (result.IsFailure)
            return Result.Failure(result.Error);
            
        return Result.Success();
    }
}
