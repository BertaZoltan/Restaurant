using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class TableSessionResponseDto
    {
        public int Id { get; set; }
        public int TableId { get; set; }

        public DateTime OpenedAt { get; set; }

        public DateTime? ClosedAt { get; set; }

        public List<OrderResponseDto> Orders { get; set; } = [];
    }
}
