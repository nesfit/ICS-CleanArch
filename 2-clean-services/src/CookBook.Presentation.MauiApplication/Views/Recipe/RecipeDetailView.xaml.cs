using CookBook.Presentation.MauiApplication.ViewModels;

namespace CookBook.Presentation.MauiApplication.Views.Recipe;

public partial class RecipeDetailView : ContentPageBase
{
	public RecipeDetailView(RecipeDetailViewModel viewModel)
        : base(viewModel)
    {
		InitializeComponent();
	}
}
