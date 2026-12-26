using TheCityGuidebook.Models;
using TheCityGuidebook.ViewModels;

namespace TheCityGuidebook.Tests
{
    [TestClass]
    public sealed class ArticleEditorViewModelTests
    {
        private static Category CreateCategory() =>
            new() { Id = 1, Name = "Main" };

        [TestMethod]
        public void SaveArticle_EmptyTitle_ShowsErrorAndDoesNotSave()
        {
            Article? savedArticle = null;
            var viewModel = new ArticleEditorViewModel(
                [CreateCategory()],
                article => savedArticle = article,
                () => { });

            viewModel.Title = "   ";
            viewModel.SaveArticleCommand.Execute(null);

            Assert.AreEqual("Enter a title for the article.", viewModel.ValidationMessage);
            Assert.IsNull(savedArticle);
        }

        [TestMethod]
        public void SaveArticle_WithoutCategory_ShowsErrorAndDoesNotSave()
        {
            Article? savedArticle = null;
            var viewModel = new ArticleEditorViewModel(
                [],
                article => savedArticle = article,
                () => { });

            viewModel.Title = "Article";
            viewModel.SaveArticleCommand.Execute(null);

            Assert.AreEqual("Select a category for the article.", viewModel.ValidationMessage);
            Assert.IsNull(savedArticle);
        }

        [TestMethod]
        public void SaveArticle_ValidData_TrimsTitleAndPassesArticleToCallback()
        {
            Article? savedArticle = null;
            var category = CreateCategory();
            var viewModel = new ArticleEditorViewModel(
                [category],
                article => savedArticle = article,
                () => { });

            viewModel.Title = "  Test article  ";
            viewModel.AddTextBlockCommand.Execute(null);
            viewModel.SaveArticleCommand.Execute(null);

            Assert.IsNotNull(savedArticle);
            Assert.AreEqual("Test article", savedArticle.Title);
            Assert.AreEqual(category.Id, savedArticle.CategoryId);
            Assert.AreEqual(1, savedArticle.Blocks.Count);
        }

        [TestMethod]
        public void AddTextBlock_AddsTextBlockWithNextSortOrder()
        {
            var viewModel = new ArticleEditorViewModel(
                [CreateCategory()],
                _ => { },
                () => { });

            viewModel.AddTextBlockCommand.Execute(null);
            viewModel.AddTextBlockCommand.Execute(null);

            Assert.AreEqual(2, viewModel.Blocks.Count);
            Assert.AreEqual(BlockType.Text, viewModel.Blocks[1].BlockType);
            Assert.AreEqual(1, viewModel.Blocks[1].SortOrder);
            Assert.AreSame(viewModel.Blocks[1], viewModel.SelectedBlock);
        }

        [TestMethod]
        public void DeleteBlock_RemovesSelectedBlockAndRenumbersRemainingBlocks()
        {
            var article = new Article
            {
                Title = "Test",
                CategoryId = 1,
                Blocks =
                [
                    new ArticleBlock { SortOrder = 0 },
                    new ArticleBlock { SortOrder = 1 },
                    new ArticleBlock { SortOrder = 2 }
                ]
            };

            var viewModel = new ArticleEditorViewModel(
                [CreateCategory()],
                _ => { },
                () => { },
                article);

            var expectedSelectedBlock = viewModel.Blocks[2];
            viewModel.SelectedBlock = viewModel.Blocks[1];
            viewModel.DeleteBlockCommand.Execute(null);

            Assert.AreEqual(2, viewModel.Blocks.Count);
            Assert.AreEqual(0, viewModel.Blocks[0].SortOrder);
            Assert.AreEqual(1, viewModel.Blocks[1].SortOrder);
            Assert.AreSame(expectedSelectedBlock, viewModel.SelectedBlock);
        }

        [TestMethod]
        public void CancelEdit_InvokesCancelCallback()
        {
            var wasCancelled = false;
            var viewModel = new ArticleEditorViewModel(
                [CreateCategory()],
                _ => { },
                () => wasCancelled = true);

            viewModel.CancelEditCommand.Execute(null);

            Assert.IsTrue(wasCancelled);
        }
    }

    [TestClass]
    public sealed class MapViewModelTests
    {
        [TestMethod]
        public void HasArticleForDistrict_ReturnsWhetherArticleExists()
        {
            var viewModel = new MapViewModel(
                [new Article { DistrictNumber = 8 }],
                _ => { });

            Assert.IsTrue(viewModel.HasArticleForDistrict(8));
            Assert.IsFalse(viewModel.HasArticleForDistrict(9));
        }

        [TestMethod]
        public void SelectDistrict_InvokesCallbackWithDistrictNumber()
        {
            var selectedDistrict = 0;
            var viewModel = new MapViewModel(
                [],
                number => selectedDistrict = number);

            viewModel.SelectDistrictCommand.Execute(8);

            Assert.AreEqual(8, selectedDistrict);
        }
    }
}