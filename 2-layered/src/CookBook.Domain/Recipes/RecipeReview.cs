using CookBook.Domain.Recipes.Errors;
using CookBook.Domain.Recipes.ValueObjects;
using CookBook.Domain.Shared;

namespace CookBook.Domain.Recipes;

public record RecipeReview : EntityBase
{
    public Guid RecipeId { get; init; }
    public int Mark { get; private set; }
    public string Description { get; private set; }

    private RecipeReview(Guid id, Guid recipeId, int mark, string description) : base(id)
    {
        RecipeId = recipeId;
        Mark = mark;
        Description = description;
    }

    internal static Result<RecipeReview> Create(Guid recipeId, int mark, string description)
    {
        if (mark is < Recipe.MinReviewMark or > Recipe.MaxReviewMark)
            return Result.Failure<RecipeReview>(RecipeReviewErrors.RecipeReviewMarkOutOfRangeError(mark));

        if (string.IsNullOrWhiteSpace(description))
            return Result.Failure<RecipeReview>(RecipeReviewErrors.RecipeReviewDescriptionRequiredError());

        if (description.Length > Recipe.MaxReviewDescriptionLength)
            return Result.Failure<RecipeReview>(RecipeReviewErrors.RecipeReviewDescriptionTooLongError());

        var id = Guid.NewGuid();
        return Result.Success(new RecipeReview(id, recipeId, mark, description));
    }
}
