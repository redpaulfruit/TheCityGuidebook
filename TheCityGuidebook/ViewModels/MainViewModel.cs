using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;

namespace TheCityGuidebook.ViewModels
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial object? CurrentView {  get; set; }

        private readonly ArticlesViewModel _articlesViewModel;
        private readonly DictionaryViewModel _dictionaryViewModel;

        public MainViewModel()
        {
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
                "Map" => new MapViewModel(),
                _ => CurrentView
            };
        }
    }
}
