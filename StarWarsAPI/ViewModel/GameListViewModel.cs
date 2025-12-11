using StarWarsAPI.Model;
using StarWarsAPI.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace StarWarsAPI.ViewModel
{
    public class PlanetListViewModel : BaseViewModel
    {
        private readonly RawApiService _apiService;
        private bool _isLoadingMore = false;
        private string _searchText = string.Empty;
        private int _currentPage = 1;

        public ObservableCollection<PlanetItem> Planets { get; } = new();

        public string SearchText
        {
            get => _searchText;
            set => SetProperty(ref _searchText, value);
        }

        public bool IsLoadingMore
        {
            get => _isLoadingMore;
            set => SetProperty(ref _isLoadingMore, value);
        }

        public ICommand LoadPlanetsCommand { get; }
        public ICommand LoadMorePlanetsCommand { get; }
        public ICommand RefreshCommand { get; }
        public ICommand PlanetSelectedCommand { get; }

        public PlanetListViewModel(RawApiService apiService)
        {
            _apiService = apiService;
            Title = "Planetas de Star Wars";

            LoadPlanetsCommand = new Command(async () => await LoadPlanetsAsync());
            LoadMorePlanetsCommand = new Command(async () => await LoadMorePlanetsAsync());
            RefreshCommand = new Command(async () => await RefreshPlanetsAsync());
            PlanetSelectedCommand = new Command<PlanetItem>(OnPlanetSelected);

            Task.Run(async () => await LoadPlanetsAsync());
        }

        private void OnPlanetSelected(PlanetItem planet)
        {
            if (planet == null)
                return;

            Application.Current?.MainPage?.DisplayAlert(planet.NameFormatted, planet.DetailsFormatted, "OK");
        }

        private async Task LoadPlanetsAsync()
        {
            if (IsBusy) return;

            try
            {
                IsBusy = true;
                PlanetListResponse? response = null;
                Planets.Clear();

                if (!string.IsNullOrWhiteSpace(SearchText))
                {
                    response = await _apiService.SearchPlanetAsync(SearchText);

                    if (response == null || response.Results == null || response.Results.Count == 0)
                    {
                        await Application.Current!.MainPage!.DisplayAlert("No encontrado",
                            $"No existe ningún Planeta llamado o similar a '{SearchText}'", "OK");
                        return;
                    }
                }
                else
                {
                    _currentPage = 1;
                    response = await _apiService.GetPlanetsAsync(_currentPage);
                }

                if (response?.Results != null)
                {
                    foreach (var planet in response.Results)
                    {
                        Planets.Add(planet);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private async Task LoadMorePlanetsAsync()
        {
            if (!string.IsNullOrWhiteSpace(SearchText) || IsLoadingMore || IsBusy)
                return;

            try
            {
                IsLoadingMore = true;
                _currentPage++;

                var response = await _apiService.GetPlanetsAsync(_currentPage);

                if (response?.Results != null)
                {
                    foreach (var planet in response.Results)
                    {
                        Planets.Add(planet);
                    }
                }
                else
                {
                    _currentPage--;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error al cargar más: {ex.Message}");
            }
            finally
            {
                IsLoadingMore = false;
            }
        }

        private async Task RefreshPlanetsAsync()
        {
            SearchText = string.Empty;
            await LoadPlanetsAsync();
        }
    }
}