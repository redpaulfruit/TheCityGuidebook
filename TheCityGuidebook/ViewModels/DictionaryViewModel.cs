using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Data;
using System.Windows.Input;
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

        private Term? _editingTerm;

        public ObservableCollection<Term> Terms { get; } = new();

        public ICollectionView FilteredTerms { get; } //Представление коллекции для фильтрации и сортировки

        public DictionaryViewModel() 
        { 
            FilteredTerms = CollectionViewSource.GetDefaultView(Terms);
            FilteredTerms.Filter = FilterTerms;

        }

        private bool FilterTerms(object obj) //Фильтрует термины на основе текста поиска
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
        private void ShowAddTermForm() //Выводит форму добавления/редактирования термина
        {
            if (IsAddFormVisible)
                return;

            _editingTerm = null;
            NewTermName = "";
            NewTermDefinition = "";
            ValidationMessage = "";
            IsAddFormVisible = true;
        }

        [RelayCommand]
        private void EditTerm(Term term)
        {
            if (IsAddFormVisible)
                return;
            _editingTerm = term;
            NewTermName = term.Name;
            NewTermDefinition = term.Definition;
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
        private void SaveNewTerm() //Сохраняет новый термин или изменения существующего термина
        {
            var name = NewTermName.Trim();
            var definition = NewTermDefinition.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(definition))
            {
                ValidationMessage = "Both name and definition are required.";
                return;
            }

            if (_editingTerm is not null)
            {
                _editingTerm.Name = name;
                _editingTerm.Definition = definition;
            }
            else
            {
                Terms.Add(new Term
                {
                    Id = Terms.Count == 0 ? 1 : Terms.Max(t => t.Id) + 1,
                    Name = name,
                    Definition = definition
                });
            }

            _editingTerm = null;
            IsAddFormVisible = false;
            ValidationMessage = "";
        }

        [RelayCommand]
        private void DeleteTerm(Term term) //Удаляет термин из коллекции
        {
            Terms.Remove(term);
        }
    }
}
