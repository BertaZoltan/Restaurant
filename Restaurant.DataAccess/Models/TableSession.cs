using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    public class TableSession
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Table")]
        public int TableId { get; set; }

        public DateTime OpenedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public virtual ICollection<Order> Orders { get; set; } = [];

        public virtual Table Table { get; set; } = null!;
    }
}
