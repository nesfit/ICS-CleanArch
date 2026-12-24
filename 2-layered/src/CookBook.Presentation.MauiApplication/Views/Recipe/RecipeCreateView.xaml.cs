using CookBook.Presentation.MauiApplication.ViewModels;

namespace CookBook.Presentation.MauiApplication.Views.Recipe;

public partial class RecipeCreateView
{
    public RecipeCreateView(RecipeCreateViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}

