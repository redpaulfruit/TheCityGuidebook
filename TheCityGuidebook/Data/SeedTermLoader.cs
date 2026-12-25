using System.IO;
using System.Text.Json;

namespace TheCityGuidebook.Data
{
    public static class SeedTermLoader
    {
        private static readonly JsonSerializerOptions JsonOptions = new()
        {
            PropertyNameCaseInsensitive = true
        };

        public static void Load(AppDataContext db)
        {
            var directory = Path.Combine(AppContext.BaseDirectory, "Data", "SeedTerms");

            if (!Directory.Exists(directory))
                throw new DirectoryNotFoundException($"Seed terms folder was not found: {directory}");

            var files = Directory.GetFiles(directory, "*.json")
                                .OrderBy(path => path, StringComparer.OrdinalIgnoreCase)
                                .ToArray();

            var knownSlugs = db.Terms
                                .Select(term => term.Slug)
                                .ToHashSet(StringComparer.OrdinalIgnoreCase);

            var fileSlugs = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            foreach (var file in files)
            {
                var json = File.ReadAllText(file);
                var seed = JsonSerializer.Deserialize<SeedTerm>(json, JsonOptions) ?? throw new InvalidDataException($"Empty term file: {file}");

                var slug = seed.Slug.Trim().ToLowerInvariant();

                if (string.IsNullOrWhiteSpace(slug) ||
                    string.IsNullOrWhiteSpace(seed.Name) ||
                    string.IsNullOrWhiteSpace(seed.Definition))
                {
                    throw new InvalidDataException(
                        $"Term data is incomplete: {file}");
                }

                if (!fileSlugs.Add(slug))
                    throw new InvalidDataException($"More than one seed term uses Slug '{slug}'");

                if (knownSlugs.Contains(slug))
                    continue;

                db.Terms.Add(new Models.Term
                {
                    Slug = slug,
                    Name = seed.Name.Trim(),
                    Definition = seed.Definition.Trim()
                });

                knownSlugs.Add(slug);
            }

            db.SaveChanges();
        }

        private sealed class SeedTerm
        {
            public string Slug { get; set; } = "";
            public string Name { get; set; } = "";
            public string Definition { get; set; } = "";
        }
    }
}
