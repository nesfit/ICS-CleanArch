using AutoMapper;
using CookBook.Application.Recipes.Models;
using CookBook.Domain.Recipes;

namespace CookBook.Application.Recipes;

/// <summary>
/// Properties with the same name are mapped automatically, only the differences are written here.
/// </summary>
public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Recipe, RecipeListResponse>()
            .ForCtorParam(nameof(RecipeListResponse.RecipeType), o => o.MapFrom(r => r.Type));

        CreateMap<Recipe, RecipeResponse>()
            .ForCtorParam(nameof(RecipeResponse.Reviews), o => o.MapFrom(r => r.Reviews.OrderByDescending(review => review.CreatedAt)))
            // Not `r.AverageMark`: it is computed in C#, so EF Core would have to load the whole recipe because of it.
            .ForCtorParam(nameof(RecipeResponse.AverageMark), o => o.MapFrom(r => r.Reviews.Average(review => (decimal?)review.Mark)));

        // IngredientName is found as Ingredient.Name and IngredientImageUrl as Ingredient.ImageUrl.
        CreateMap<RecipeIngredient, RecipeIngredientResponse>();
        CreateMap<RecipeReview, RecipeReviewResponse>();
    }
}
