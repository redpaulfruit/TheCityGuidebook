using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Text;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.ViewModels
{
    public partial class MapViewModel : ObservableObject
    {
        private readonly Action<int> _selectDistrict;
        private readonly HashSet<int> _districtsWithArticles;

        public MapViewModel(IEnumerable<Article> articles, Action<int> selectDistrict)
        {
            _selectDistrict = selectDistrict;
            _districtsWithArticles = articles.Where(article => article.DistrictNumber.HasValue)
                                             .Select(article => article.DistrictNumber!.Value)
                                             .ToHashSet();
        }

        public bool HasArticleForDistrict(int number) =>
            _districtsWithArticles.Contains(number);

        [RelayCommand]
        private void SelectDistrict(int districtNumber) =>
            _selectDistrict(districtNumber);
    }
}
