using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows.Data;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.ViewModels
{
    public partial class DictionaryViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial string? SearchText {  get; set; }

        public ObservableCollection<Term> Terms { get; } = new();

        public ICollectionView FilteredTerms { get; }

        public DictionaryViewModel() 
        { 
            FilteredTerms = CollectionViewSource.GetDefaultView(Terms);
            FilteredTerms.Filter = FilterTerms;

            LoadTestData();
        }

        private bool FilterTerms(object obj)
        {
            if (obj is not Term term)
                return false;

            var query = SearchText?.Trim();

            return string.IsNullOrEmpty(query) || term.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase) || term.Definition.Contains(query, StringComparison.OrdinalIgnoreCase);
        }

        partial void OnSearchTextChanged(string? value)
        {
            FilteredTerms.Refresh();
        }

        private void LoadTestData()
        {
            Terms.Add(new Term
            {
                Id = 1,
                Name = "Test1",
                Definition = "First Test Description"
            });

            Terms.Add(new Term
            {
                Id = 2,
                Name = "Test2",
                Definition = "Second Test Description"
            });
        }
    }
}
