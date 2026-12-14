using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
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

        [ObservableProperty]
        public partial bool IsAddFormVisible { get; set; }
        [ObservableProperty]
        public partial string NewTermName { get; set; } ="";
        [ObservableProperty]
        public partial string NewTermDefinition { get; set; } = "";
        [ObservableProperty]
        public partial string ValidationMessage { get; set; } ="";

        public ObservableCollection<Term> Terms { get; } = new();

        public ICollectionView FilteredTerms { get; }

        public DictionaryViewModel() 
        { 
            FilteredTerms = CollectionViewSource.GetDefaultView(Terms);
            FilteredTerms.Filter = FilterTerms;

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

        [RelayCommand]
        private void ShowAddTermForm()
        {
            NewTermName = "";
            NewTermDefinition = "";
            IsAddFormVisible = true;
        }

        [RelayCommand]
        private void CancelAddTerm()
        {
            IsAddFormVisible = false;
            ValidationMessage = "";
        }

        [RelayCommand]
        private void SaveNewTerm()
        {
            var name = NewTermName.Trim();
            var definition = NewTermDefinition.Trim();
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(definition))
            {
                ValidationMessage = "Both name and definition are required.";
                return;
            }

            Terms.Add(new Term
            {
                Id = Terms.Count == 0 ? 1 : Terms.Max(t => t.Id) + 1,
                Name = name,
                Definition = definition
            });
            IsAddFormVisible = false;
            ValidationMessage = "";
        }
    }
}
