using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TheCityGuidebook.Models
{
    /// <summary>
    /// Категории для статей
    /// </summary>
    [Table("Categories")]
    public class Category
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";

        public ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}
