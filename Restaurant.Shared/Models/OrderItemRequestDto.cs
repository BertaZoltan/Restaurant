using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class OrderItemRequestDto
    {
        public int MenuItemId { get; set; }

        public int Quantity { get; set; }

        public string? Note { get; set; }
    }
}
