using Microsoft.EntityFrameworkCore;
using System.IO;
using System.Text.Json;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.Data;

public static class SeedArticleLoader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static void Load(AppDataContext db)
    {
        var directory = Path.Combine(
            AppContext.BaseDirectory, "Data", "SeedArticles");

        if (!Directory.Exists(directory))
            throw new DirectoryNotFoundException(
                $"Seed articles folder was not found: {directory}");

        var files = Directory.GetFiles(directory, "district-*.json")
            .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
            .ToArray();

        var knownDistricts = db.Articles
            .Select(article => article.DistrictNumber)
            .ToList()
            .Where(number => number.HasValue)
            .Select(number => number!.Value)
            .ToHashSet();

        var fileDistricts = new HashSet<int>();
        var categories = db.Categories.ToList();

        foreach (var file in files)
        {
            var json = File.ReadAllText(file);
            var seed = JsonSerializer.Deserialize<SeedArticle>(json, JsonOptions)
                ?? throw new InvalidDataException($"Empty article file: {file}");

            if (seed.DistrictNumber <= 0 ||
                string.IsNullOrWhiteSpace(seed.Title) ||
                string.IsNullOrWhiteSpace(seed.CategoryName) ||
                seed.Blocks is null ||
                seed.Blocks.Count == 0)
            {
                throw new InvalidDataException(
                    $"Article data is incomplete: {file}");
            }

            if (!fileDistricts.Add(seed.DistrictNumber))
                throw new InvalidDataException(
                    $"More than one seed article uses district {seed.DistrictNumber}.");

            if (knownDistricts.Contains(seed.DistrictNumber))
                continue;

            var category = categories.FirstOrDefault(item =>
                string.Equals(item.Name, seed.CategoryName,
                    StringComparison.OrdinalIgnoreCase));

            if (category is null)
            {
                category = new Category { Name = seed.CategoryName };
                db.Categories.Add(category);
                categories.Add(category);
            }

            var article = new Article
            {
                DistrictNumber = seed.DistrictNumber,
                Title = seed.Title.Trim(),
                Category = category,
                Blocks = seed.Blocks.Select((block, index) =>
                    new ArticleBlock
                    {
                        SortOrder = index,
                        BlockType = BlockType.Text,
                        Caption = block.Caption,
                        Text = block.Text
                    }).ToList()
            };

            db.Articles.Add(article);
            knownDistricts.Add(seed.DistrictNumber);
        }

        db.SaveChanges();
    }

    private sealed class SeedArticle
    {
        public int DistrictNumber { get; set; }
        public string Title { get; set; } = "";
        public string CategoryName { get; set; } = "";
        public List<SeedBlock> Blocks { get; set; } = new();
    }

    private sealed class SeedBlock
    {
        public string? Caption { get; set; }
        public string? Text { get; set; }
    }
}