using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace TheCityGuidebook.Models
{
    /// <summary>
    /// Термин с определением
    /// </summary>
    [ObservableObject]
    [Table("Terms")]
    public partial class Term
    {
        public int Id { get; set; }
        public string Slug { get; set; } = "";
        [ObservableProperty]
        public partial string Name { get; set; } = "";
        [ObservableProperty]
        public partial string Definition { get; set; } = "";
    }
}
