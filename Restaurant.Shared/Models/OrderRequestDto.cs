using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class OrderRequestDto
    {
        public int TableSessionId { get; set; }

        public List<OrderItemRequestDto> OrderItems { get; set; } = [];
    }
}
