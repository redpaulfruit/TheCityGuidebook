using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TheCityGuidebook.Services;

namespace TheCityGuidebook.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial object? CurrentView {  get; set; }

        private readonly ArticlesViewModel _articlesViewModel;
        private readonly DictionaryViewModel _dictionaryViewModel;

        private readonly INotificationService _notificationService;

        public MainViewModel(INotificationService notificationService)
        {
            _notificationService = notificationService;

            _articlesViewModel = new ArticlesViewModel();
            _dictionaryViewModel = new DictionaryViewModel();

            CurrentView = new HomeViewModel();
        }

        [RelayCommand]
        private void Navigation(string destination)
        {
            if (string.IsNullOrWhiteSpace(destination))
                return;

            CurrentView = destination switch
            {
                "Home" => new HomeViewModel(),
                "Articles" => _articlesViewModel,
                "Dictionary" => _dictionaryViewModel,
                "Map" => new MapViewModel(_articlesViewModel.Articles, OpenDistrictArticle),
                _ => CurrentView
            };
        }

        private void OpenDistrictArticle(int districtNumber)
        {
            var article = _articlesViewModel.Articles.FirstOrDefault(a => a.DistrictNumber == districtNumber);

            if (article is null)
            {
                _notificationService.ShowInformation("Article Not Found", $"There is no article for district {districtNumber}.");
                return;
            }

            _articlesViewModel.SelectedArticle = article;
            CurrentView = _articlesViewModel;
        }
    }
}
