using CookBook.Presentation.MauiApplication.ViewModels;

namespace CookBook.Presentation.MauiApplication.Views.Recipe;

public partial class RecipeListView : ContentPageBase
{
	public RecipeListView(RecipeListViewModel viewModel)
		: base(viewModel)
	{
		InitializeComponent();
	}
}
