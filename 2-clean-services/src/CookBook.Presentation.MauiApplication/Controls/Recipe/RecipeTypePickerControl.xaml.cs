using CookBook.Domain.Recipes.Enums;
using CookBook.Presentation.MauiApplication.Helpers;

namespace CookBook.Presentation.MauiApplication.Controls.Recipe;

public partial class RecipeTypePickerControl
{
    public RecipeTypePickerControl()
    {
        InitializeComponent();
        
        var manager = (DynamicLocalizationManager)Microsoft.Maui.Controls.Application.Current!.Resources["RecipeControlsLocalizationManager"];
        manager.PropertyChanged += (_, __) => RefreshOptions();
        
    }

    public static readonly BindableProperty SelectedRecipeTypeProperty =
        BindableProperty.Create(nameof(SelectedRecipeType), typeof(RecipeType?), typeof(RecipeTypePickerControl), defaultBindingMode: BindingMode.TwoWay);

    public RecipeType? SelectedRecipeType
    {
        get => (RecipeType?)GetValue(SelectedRecipeTypeProperty);
        set => SetValue(SelectedRecipeTypeProperty, value);
    }

    public List<RecipeType?> RecipeTypes { get; private set; } =
        new List<RecipeType?> { null }
            .Concat(Enum.GetValues<RecipeType>().Cast<RecipeType?>())
            .ToList();
    
    private void RefreshOptions()
    {
        RecipeTypes = new List<RecipeType?> { null }
            .Concat(Enum.GetValues<RecipeType>().Cast<RecipeType?>())
            .ToList();
        OnPropertyChanged(nameof(RecipeTypes));
    }
}



