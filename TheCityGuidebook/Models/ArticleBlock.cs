using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TheCityGuidebook.Models
{
    /// <summary>
    /// Блок для статьи
    /// </summary>
    [Table("ArticleBlocks")]
    public class ArticleBlock
    {
        public int Id { get; set; }
        public int SortOrder { get; set; }
        public BlockType BlockType { get; set; }
        public string? Caption { get; set; }
        public string? Text { get; set; }
        public string? ImagePath { get; set; }
        
        public int ArticleId { get; set; }
        public Article Article { get; set; } = null!;
    }
}
