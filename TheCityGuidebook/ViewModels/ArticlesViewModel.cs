using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.ViewModels
{
    public partial class ArticlesViewModel : ObservableObject
    {
        public ObservableCollection<Article> Articles { get; } = new();

        [ObservableProperty]
        public partial Article? SelectedArticle {  get; set; }
        public ArticlesViewModel() 
        {
            LoadTestData();
        }

        private void LoadTestData()
        {
            var testArticle = new Article { Id = 1, Title = "Город", Category = new Category { Name = "Основные" } };
            testArticle.Blocks.Add(new ArticleBlock { BlockType = BlockType.Text, Caption = "Testing", Text = "TestingTestingTestingTestingTestingTestingTestingTestingTestingTestingTestingTestingTestingTestingTesting" });

            Articles.Add(testArticle);
        }
    }
}
