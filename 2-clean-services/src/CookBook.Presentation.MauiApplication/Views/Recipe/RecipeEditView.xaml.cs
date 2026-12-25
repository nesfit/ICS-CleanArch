using CookBook.Presentation.MauiApplication.ViewModels;

namespace CookBook.Presentation.MauiApplication.Views.Recipe;

public partial class RecipeEditView : ContentPageBase
{
    public RecipeEditView(RecipeEditViewModel viewModel)
        : base(viewModel)
    {
        InitializeComponent();
    }
}
