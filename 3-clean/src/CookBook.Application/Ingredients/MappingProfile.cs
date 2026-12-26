using AutoMapper;
using CookBook.Application.Ingredients.Models;
using CookBook.Domain.Ingredients;

namespace CookBook.Application.Ingredients;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Ingredient, IngredientListResponse>();
        CreateMap<Ingredient, IngredientResponse>();
    }
}
