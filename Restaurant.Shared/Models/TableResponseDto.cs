using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class TableResponseDto
    {
        public int Id { get; set; }

        public string Name { get; set; } = null!;

        public string TableCode { get; set; } = null!;

        public bool IsOpen { get; set; }
        public TableSessionResponseDto? CurrentSession { get; set; }
    }
}
