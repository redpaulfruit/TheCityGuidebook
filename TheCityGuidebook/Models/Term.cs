using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TheCityGuidebook.Models
{
    /// <summary>
    /// Термин с определением
    /// </summary>
    [Table("Terms")]
    public class Term
    {
        public int Id { get; set; }
        public string Name { get; set; } = "";
        public string Definition { get; set; } = "";
    }
}
