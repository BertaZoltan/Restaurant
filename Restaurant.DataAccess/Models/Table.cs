using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    public class Table
    {
        [Key]
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string TableCode { get; set; } = null!;
        public DateTime? DeletedAt { get; set; }
        public virtual ICollection<TableSession> Sessions { get; set; } = [];
    }
}
