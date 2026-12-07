using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Új rendelés leadásához használt kérés (DTO).
    /// </summary>
    public class OrderRequestDto
    {
        /// <summary>
        /// Annak a nyitott asztali munkamenetnek az egyedi azonosítója, amelyhez a rendelést leadják.
        /// </summary>
        /// <example>1</example>
        public int TableSessionId { get; set; }

        /// <summary>
        /// A rendelésben szereplő tételek és mennyiségek listája.
        /// </summary>
        [MinLength(1, ErrorMessage = "A rendelésnek legalább egy tételt tartalmaznia kell.")]
        public List<OrderItemRequestDto> OrderItems { get; set; } = [];
    }
}
