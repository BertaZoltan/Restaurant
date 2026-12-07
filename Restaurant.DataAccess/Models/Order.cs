using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    public class Order
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("TableSession")]
        public int TableSessionId { get; set; }

        public DateTime CreatedAt { get; set; }

        public OrderStatus Status { get; set; }

        public string? RejectionReason { get; set; }

        public virtual TableSession TableSession { get; set; } = null!;

        public virtual ICollection<OrderItem> OrderItems { get; set; } = [];
    }
}
