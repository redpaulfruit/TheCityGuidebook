using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.ViewModels
{
    public partial class ArticleEditorViewModel : ObservableObject
    {
        public ObservableCollection<ArticleBlock> Blocks { get; } = new();

        [ObservableProperty]
        public partial ArticleBlock? SelectedBlock { get; set; }

        [ObservableProperty]
        public partial string Title { get; set; } = "";

        public ObservableCollection<Category> Categories { get; } = new();

        [ObservableProperty]
        public partial Category? SelectedCategory { get; set; }

        private readonly Action<Article> _save;
        private readonly Action _cancel;

        private readonly Article? _originalArticle;

        [ObservableProperty]
        public partial string ValidationMessage { get; set; } = "";

        public ArticleEditorViewModel(IEnumerable<Category> categories, Action<Article> save, Action cancel, Article? article = null)
        {
            foreach (var category in categories)
                Categories.Add(category);
            _save = save;
            _cancel = cancel;
            _originalArticle = article;

            SelectedCategory = article is null ? Categories.FirstOrDefault() 
                                                : Categories.FirstOrDefault(c => c.Id == article.CategoryId) 
                                                ?? Categories.FirstOrDefault();

            if (article is null)
                return;

            Title = article.Title;

            foreach (var block in article.Blocks.OrderBy(b => b.SortOrder))
            {
                Blocks.Add(new ArticleBlock
                {
                    Id = block.Id,
                    SortOrder = block.SortOrder,
                    BlockType = block.BlockType,
                    Caption = block.Caption,
                    Text = block.Text,
                    ImagePath = block.ImagePath
                });
            }
        }

        [RelayCommand]
        private void SaveArticle()
        {
            if (string.IsNullOrWhiteSpace(Title))
            {
                ValidationMessage = "Enter a title for the article.";
                return;
            }
            if (SelectedCategory is null)
            {
                ValidationMessage = "Select a category for the article.";
                return;
            }

            var article = new Article
            {
                Id = _originalArticle?.Id ?? 0,
                DistrictNumber = _originalArticle?.DistrictNumber,
                Title = Title.Trim(),
                Category = SelectedCategory,
                CategoryId = SelectedCategory.Id,
                Blocks = Blocks.ToList()
            };

            _save(article);
        }

        [RelayCommand]
        private void AddTextBlock()
        {
            var block = new ArticleBlock
            {
                BlockType = BlockType.Text,
                SortOrder = Blocks.Count,
                Caption = "New Block",
                Text = ""
            };
            Blocks.Add(block);
            SelectedBlock = block;
        }

        [RelayCommand]
        private void CancelEdit() => _cancel();

        [RelayCommand(CanExecute = nameof(CanDeleteBlock))]
        private void DeleteBlock()
        {
            if (SelectedBlock is not { } block)
                return;

            var index = Blocks.IndexOf(block);
            Blocks.Remove(block);

            for (var i = 0; i  < Blocks.Count; i++)
                Blocks[i].SortOrder = i;

            SelectedBlock = Blocks.Count == 0 ? null : Blocks[Math.Min(index, Blocks.Count - 1)];
        }

        private bool CanDeleteBlock() => SelectedBlock is not null;

        partial void OnSelectedBlockChanged(ArticleBlock? value) => DeleteBlockCommand.NotifyCanExecuteChanged();
    }
}
