using CookBook.Application.Abstraction;
using CookBook.Application.ExternalInterfaces;
using CookBook.Application.Recipes.Models;
using CookBook.Domain;
using CookBook.Domain.Recipes;
using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;

namespace CookBook.Application.Recipes.Commands;

public record AddReviewToRecipeCommand(RecipeId RecipeId, AddRecipeReviewRequest Request) : ICommand<RecipeReviewId>;

internal sealed class AddReviewToRecipeCommandHandler(IRepository<Recipe, RecipeId> recipeRepository)
    : ICommandHandler<AddReviewToRecipeCommand, RecipeReviewId>
{
    public async Task<Result<RecipeReviewId>> Handle(AddReviewToRecipeCommand request, CancellationToken cancellationToken)
    {
        var recipe = await recipeRepository.GetByIdAsync(request.RecipeId);
        if (recipe is null)
        {
            return Result.Failure<RecipeReviewId>(RecipeErrors.RecipeNotFoundError(request.RecipeId));
        }

        var result = recipe.AddReview(request.Request.Rating, request.Request.Comment);
        if (result.IsFailure)
        {
            return Result.Failure<RecipeReviewId>(result.Error);
        }

        return Result.Success(result.Value);
    }
}
