using StarWarsAPI.ViewModel;

namespace StarWarsAPI.Views;

public partial class PlanetListPage : ContentPage
{
    public PlanetListPage(PlanetListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}