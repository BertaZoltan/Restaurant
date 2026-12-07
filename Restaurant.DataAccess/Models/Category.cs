using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    public class Category
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public virtual ICollection<MenuItem> MenuItems { get; set; } = [];
    }
}
