using StarWarsAPI.Views;

namespace StarWarsAPI
{
    public partial class App : Application
    {
        public App(PlanetListPage planetListPage)
        {
            InitializeComponent();

            MainPage = new NavigationPage(planetListPage);
        }

        private void InitializeComponent()
        {
            throw new NotImplementedException();
        }
    }
}