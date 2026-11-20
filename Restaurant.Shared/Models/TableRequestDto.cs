using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class TableRequestDto
    {

        public string Name { get; set; } = null!;

        public string TableCode { get; set; } = null!;
    }
}
