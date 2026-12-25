using Microsoft.EntityFrameworkCore;
using System.IO;
using TheCityGuidebook.Models;

namespace TheCityGuidebook.Data
{
    public class AppDataContext : DbContext
    {
        public static string DbPath { get; } = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "TheCityGuidebook", "TheCityGuidebook.db");
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Term>()
                .HasIndex(term => term.Slug)
                .IsUnique();
        }

        public DbSet<Term> Terms => Set<Term>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Article> Articles => Set<Article>();
        public DbSet<ArticleBlock> ArticleBlocks => Set<ArticleBlock>();
    }
}
