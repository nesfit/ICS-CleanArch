using System.Globalization;
using CommunityToolkit.Maui.Converters;
using CookBook.Domain.Recipes.Enums;
using CookBook.Presentation.MauiApplication.Resources.Texts;

namespace CookBook.Presentation.MauiApplication.Converters;

public class FoodTypeToStringConverter : BaseConverterOneWay<RecipeType?, string>
{
    public override string ConvertFrom(RecipeType? value, CultureInfo? culture)
        => value is null
            ? "-"
            : FoodTypeTexts.ResourceManager.GetString(value.Value.ToString(), culture)
              ?? FoodTypeTexts.None;

    public override string DefaultConvertReturnValue { get; set; } = FoodTypeTexts.None;
}
