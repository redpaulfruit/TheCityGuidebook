using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.EntityFrameworkCore;
using System.Collections.ObjectModel;
using TheCityGuidebook.Data;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.ViewModels
{
    public partial class ArticlesViewModel : ObservableObject
    {
        public ObservableCollection<Article> Articles { get; } = new();

        private readonly List<Category> _categories = new();

        [ObservableProperty]
        private object? displayedContent;

        [ObservableProperty]
        public partial Article? SelectedArticle { get; set; }

        public ArticlesViewModel()
        {
            using var db = new AppDataContext();

            if (!db.Categories.Any())
            {
                db.Categories.Add(new Category { Name = "Main" });
                db.SaveChanges();
            }

            _categories.AddRange(db.Categories.OrderBy(c => c.Name).ToList());

            var articles = db.Articles
                .Include(a => a.Category)
                .Include(a => a.Blocks)
                .AsNoTracking()
                .ToList();

            foreach (var article in articles)
                Articles.Add(article);
        }

        [RelayCommand(CanExecute = nameof(CanCreateArticle))]
        private void CreateArticle()
        {
            DisplayedContent = new ArticleEditorViewModel(
                _categories,
                OnArticleSaved,
                () => DisplayedContent = SelectedArticle);
        }

        private bool CanCreateArticle() =>
            DisplayedContent is not ArticleEditorViewModel;

        private void OnArticleSaved(Article article)
        {
            int id;

            using (var db = new AppDataContext())
            {
                var newArticle = new Article
                {
                    Title = article.Title,
                    DistrictNumber = article.DistrictNumber,
                    CategoryId = article.CategoryId,
                    Blocks = article.Blocks.Select(CopyBlock).ToList()
                };

                db.Articles.Add(newArticle);
                db.SaveChanges();
                id = newArticle.Id;
            }

            var savedArticle = LoadArticle(id);
            Articles.Add(savedArticle);
            SelectedArticle = savedArticle;
            DisplayedContent = savedArticle;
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

        private bool CanEditArticle() =>
            SelectedArticle is not null &&
            DisplayedContent is not ArticleEditorViewModel;

        private void OnArticleUpdated(Article original, Article edited)
        {
            var index = Articles.IndexOf(original);
            if (index < 0)
                return;

            using (var db = new AppDataContext())
            {
                var savedArticle = db.Articles
                    .Include(a => a.Blocks)
                    .SingleOrDefault(a => a.Id == original.Id)
                    ?? throw new InvalidOperationException("The article no longer exists in the database.");

                savedArticle.Title = edited.Title;
                savedArticle.CategoryId = edited.CategoryId;

                db.ArticleBlocks.RemoveRange(savedArticle.Blocks);
                savedArticle.Blocks.Clear();

                foreach (var block in edited.Blocks)
                    savedArticle.Blocks.Add(CopyBlock(block));

                db.SaveChanges();
            }

            var updatedArticle = LoadArticle(original.Id);
            Articles[index] = updatedArticle;
            SelectedArticle = updatedArticle;
            DisplayedContent = updatedArticle;
        }

        [RelayCommand(CanExecute = nameof(CanDeleteArticle))]
        private void DeleteArticle()
        {
            if (SelectedArticle is not { DistrictNumber: null } article)
                return;

            using (var db = new AppDataContext())
            {
                var savedArticle = db.Articles.SingleOrDefault(a => a.Id == article.Id)
                    ?? throw new InvalidOperationException("The article no longer exists in the database.");

                if (savedArticle.DistrictNumber is not null)
                    return;

                db.Articles.Remove(savedArticle);
                db.SaveChanges();
            }

            Articles.Remove(article);
            SelectedArticle = null;
        }

        private bool CanDeleteArticle() =>
            SelectedArticle is not null &&
            DisplayedContent is not ArticleEditorViewModel &&
            SelectedArticle?.DistrictNumber is null;

        private static Article LoadArticle(int id)
        {
            using var db = new AppDataContext();

            return db.Articles
                .Include(a => a.Category)
                .Include(a => a.Blocks)
                .AsNoTracking()
                .Single(a => a.Id == id);
        }

        private static ArticleBlock CopyBlock(ArticleBlock block)
        {
            return new ArticleBlock
            {
                SortOrder = block.SortOrder,
                BlockType = block.BlockType,
                Caption = block.Caption,
                Text = block.Text,
                ImagePath = block.ImagePath
            };
        }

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

        public bool CanBrowseArticles =>
            DisplayedContent is not ArticleEditorViewModel;
    }
}