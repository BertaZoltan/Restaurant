using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class OrderResponseDto
    {
        public int Id { get; set; }
        public int TableSessionId { get; set; }
        public string TableName { get; set; } = null!;
        public DateTime CreatedAt { get; set; }
        public OrderStatus Status { get; set; }
        public string? RejectionReason { get; set; }
        public List<OrderItemResponseDto> OrderItems { get; set; } = [];
    }
}
