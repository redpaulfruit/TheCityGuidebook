using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.ViewModels
{
    public partial class ArticlesViewModel : ObservableObject
    {
        public ObservableCollection<Article> Articles { get; } = new();

        private readonly List<Category> _categories =
        [
            new Category { Id = 1, Name = "Main" }
        ];

        [ObservableProperty]
        private object? displayedContent;

        [ObservableProperty]
        public partial Article? SelectedArticle {  get; set; }
        
        public ArticlesViewModel() 
        {
            
        }

        [RelayCommand(CanExecute = nameof(CanCreateArticle))]
        private void CreateArticle()
        {
            DisplayedContent = new ArticleEditorViewModel(_categories, OnArticleSaved, () => DisplayedContent = SelectedArticle);
        }

        private bool CanCreateArticle() => DisplayedContent is not ArticleEditorViewModel;

        private void OnArticleSaved(Article article)
        {
            Articles.Add(article);
            SelectedArticle = article;
            DisplayedContent = article;
        }

        [RelayCommand(CanExecute = nameof(CanEditArticle))]
        private void EditArticle()
        {
            if (SelectedArticle is not { } original)
                return;
            DisplayedContent = new ArticleEditorViewModel(
                _categories,
                edited => OnArticleUpdated(original, edited),
                () => DisplayedContent = original,
                original);
        }

        private bool CanEditArticle() => SelectedArticle is not null && DisplayedContent is not ArticleEditorViewModel;

        private void OnArticleUpdated(Article original, Article edited)
        {
            var index = Articles.IndexOf(original);
            if (index < 0)
                return;

            Articles[index] = edited;
            SelectedArticle = edited;
            DisplayedContent = edited;
        }

        [RelayCommand(CanExecute = nameof(CanDeleteArticle))]
        private void DeleteArticle()
        {
            if (SelectedArticle is not { } article)
                return;
            Articles.Remove(article);
            SelectedArticle = null;
        }

        private bool CanDeleteArticle() => SelectedArticle is not null && DisplayedContent is not ArticleEditorViewModel;

        partial void OnSelectedArticleChanged(Article? value)
        {
            DisplayedContent = value;
            EditArticleCommand.NotifyCanExecuteChanged();
            DeleteArticleCommand.NotifyCanExecuteChanged();
        }

        partial void OnDisplayedContentChanged(object? value)
        {
            CreateArticleCommand.NotifyCanExecuteChanged();
            EditArticleCommand.NotifyCanExecuteChanged();
            DeleteArticleCommand.NotifyCanExecuteChanged();
            OnPropertyChanged(nameof(CanBrowseArticles));
        }
        public bool CanBrowseArticles => DisplayedContent is not ArticleEditorViewModel;
    }
}
