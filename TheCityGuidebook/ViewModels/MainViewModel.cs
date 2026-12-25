using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using TheCityGuidebook.Services;
using TheCityGuidebook.Models;
using TheCityGuidebook.Migrations;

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

        [RelayCommand]
        private void OpenInternalLink(InternalLinkTarget target)
        {
            if (target.Kind == InternalLinkKind.District && int.TryParse(target.Value, out var districtNumber))
            {
                OpenDistrictArticle(districtNumber);
                return;
            }

            if (target.Kind == InternalLinkKind.Term)
            {
                var term = _dictionaryViewModel.Terms.FirstOrDefault(item => string.Equals(item.Slug, target.Value, StringComparison.OrdinalIgnoreCase));

                if (term is null)
                {
                    _notificationService.ShowInformation("Term Not Found", $"There is no term with Slug '{target.Value}'.");
                    return;
                }

                _dictionaryViewModel.SearchText = term.Name;
                CurrentView = _dictionaryViewModel;
            }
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
