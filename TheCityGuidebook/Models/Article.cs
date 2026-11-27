using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TheCityGuidebook.Models
{
    /// <summary>
    /// Статьи
    /// </summary>
    [Table("Articles")]
    public class Article
    {
        public int Id { get; set; }
        public string Title { get; set; } = "";
        public int? DistrictNumber { get; set; } //Номер района (Если статья о районе)

        public int CategoryId { get; set; }
        public Category Category { get; set; } = null!;

        public ICollection<ArticleBlock> Blocks { get; set; } = new List<ArticleBlock>();
    }
}
