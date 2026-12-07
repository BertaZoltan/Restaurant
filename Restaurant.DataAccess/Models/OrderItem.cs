using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    public class OrderItem
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Order")]
        public int OrderId { get; set; }

        [ForeignKey("MenuItem")]
        public int MenuItemId { get; set; }

        public int Quantity { get; set; }

        public int UnitPrice { get; set; }

        public string? Note { get; set; }

        public virtual Order Order { get; set; } = null!;

        public virtual MenuItem MenuItem { get; set; } = null!;
    }
}
