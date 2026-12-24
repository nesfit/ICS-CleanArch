using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Domain;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes.Commands;

public record RemoveReviewFromRecipeCommand(RecipeId RecipeId, RecipeReviewId ReviewId) : ICommand;

internal sealed class RemoveReviewFromRecipeCommandHandler(IRepository<Recipe, RecipeId> recipeRepository)
    : ICommandHandler<RemoveReviewFromRecipeCommand>
{
    public async Task<Result> Handle(RemoveReviewFromRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = await recipeRepository.GetByIdAsync(request.RecipeId);
        if (recipe is null)
        {
            return Result.Failure(RecipeErrors.RecipeNotFoundError(request.RecipeId));
        }

        var result = recipe.RemoveReview(request.ReviewId);
        if (result.IsFailure)
        {
            return Result.Failure(result.Error);
        }

        return Result.Success();
    }
}
