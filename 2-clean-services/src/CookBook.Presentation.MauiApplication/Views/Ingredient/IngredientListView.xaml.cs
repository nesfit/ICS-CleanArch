using CookBook.Presentation.MauiApplication.ViewModels;

namespace CookBook.Presentation.MauiApplication.Views.Ingredient;

public partial class IngredientListView : ContentPageBase
{
	public IngredientListView(IngredientListViewModel viewModel)
		: base(viewModel)
	{
		InitializeComponent();
	}
}
