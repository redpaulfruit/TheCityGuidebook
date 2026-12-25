using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using TheCityGuidebook.Data;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.ViewModels
{
    public partial class DictionaryViewModel : ObservableObject
    {
        [ObservableProperty]
        public partial string? SearchText { get; set; }

        [ObservableProperty]
        public partial bool IsAddFormVisible { get; set; }

        [ObservableProperty]
        public partial string NewTermName { get; set; } = "";

        [ObservableProperty]
        public partial string NewTermDefinition { get; set; } = "";

        [ObservableProperty]
        public partial string NewTermSlug { get; set; } = "";

        [ObservableProperty]
        public partial string ValidationMessage { get; set; } = "";

        [ObservableProperty]
        public partial bool IsTermSlugReadOnly { get; set; } = true;

        private Term? _editingTerm;

        public ObservableCollection<Term> Terms { get; } = new();

        public ICollectionView FilteredTerms { get; }

        public DictionaryViewModel()
        {
            FilteredTerms = CollectionViewSource.GetDefaultView(Terms);
            FilteredTerms.Filter = FilterTerms;

            using var db = new AppDataContext();
            foreach (var term in db.Terms
                         .AsNoTracking()
                         .OrderBy(term => term.Name))
            {
                Terms.Add(term);
            }
        }

        private bool FilterTerms(object obj)
        {
            if (obj is not Term term)
                return false;

            var query = SearchText?.Trim();

            return string.IsNullOrEmpty(query)
                || term.Name.Contains(query, StringComparison.CurrentCultureIgnoreCase)
                || term.Definition.Contains(query, StringComparison.CurrentCultureIgnoreCase);
        }

        partial void OnSearchTextChanged(string? value) =>
            FilteredTerms.Refresh();

        [RelayCommand]
        private void ShowAddTermForm()
        {
            if (IsAddFormVisible)
                return;

            IsTermSlugReadOnly = false;
            _editingTerm = null;
            NewTermName = "";
            NewTermDefinition = "";
            NewTermSlug = "";
            ValidationMessage = "";
            IsAddFormVisible = true;
        }

        [RelayCommand]
        private void EditTerm(Term term)
        {
            if (IsAddFormVisible)
                return;

            IsTermSlugReadOnly = !string.IsNullOrWhiteSpace(term.Slug);
            _editingTerm = term;
            NewTermName = term.Name;
            NewTermDefinition = term.Definition;
            NewTermSlug = term.Slug;
            ValidationMessage = "";
            IsAddFormVisible = true;
        }

        [RelayCommand]
        private void CancelAddTerm()
        {
            _editingTerm = null;
            IsAddFormVisible = false;
            ValidationMessage = "";
        }

        [RelayCommand]
        private void SaveNewTerm()
        {
            var name = NewTermName.Trim();
            var definition = NewTermDefinition.Trim();
            var slug = NewTermSlug.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(definition))
            {
                ValidationMessage = "Both name and definition are required.";
                return;
            }

            if (string.IsNullOrWhiteSpace(slug))
            {
                ValidationMessage = "Slug is required.";
                return;
            }

            using var db = new AppDataContext();

            var editingTermId = _editingTerm?.Id ?? 0;

            if (db.Terms.Any(term => term.Slug == slug && term.Id != editingTermId))
            {
                ValidationMessage = "This Slug is already in use.";
                return;
            }

            if (_editingTerm is { } editingTerm)
            {
                var savedTerm = db.Terms.SingleOrDefault(term => term.Id == editingTerm.Id)
                    ?? throw new InvalidOperationException(
                        "The term no longer exists in the database.");

                if (string.IsNullOrWhiteSpace(savedTerm.Slug))
                    savedTerm.Slug = slug;

                savedTerm.Name = name;
                savedTerm.Definition = definition;
                db.SaveChanges();

                editingTerm.Name = name;
                editingTerm.Definition = definition;
                editingTerm.Slug = savedTerm.Slug;
            }
            else
            {
                var newTerm = new Term
                {
                    Slug = slug,
                    Name = name,
                    Definition = definition
                };

                db.Terms.Add(newTerm);
                db.SaveChanges(); // Здесь база присваивает newTerm.Id.
                Terms.Add(newTerm);
            }

            _editingTerm = null;
            IsAddFormVisible = false;
            ValidationMessage = "";
        }

        [RelayCommand]
        private void DeleteTerm(Term term)
        {
            using var db = new AppDataContext();

            var savedTerm = db.Terms.SingleOrDefault(item => item.Id == term.Id)
                ?? throw new InvalidOperationException(
                    "The term no longer exists in the database.");

            db.Terms.Remove(savedTerm);
            db.SaveChanges();

            Terms.Remove(term);
        }
    }
}