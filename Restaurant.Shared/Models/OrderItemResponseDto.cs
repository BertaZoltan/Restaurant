using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class OrderItemResponseDto
    {
        public int Id { get; set; }

        public int MenuItemId { get; set; }

        public string MenuItemName { get; set; } = null!;

        public int Quantity { get; set; }

        public int UnitPrice { get; set; }

        public string? Note { get; set; }
    }
}
