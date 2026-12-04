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

        public MainViewModel()
        {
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
                "Articles" => new ArticlesViewModel(),
                "Dictionary" => new DictionaryViewModel(),
                "Map" => new MapViewModel(),
                _ => CurrentView
            };
        }
    }
}
