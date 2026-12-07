using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Egy asztali munkamenetet reprezentáló válasz (DTO).
    /// </summary>
    public class TableSessionResponseDto
    {
        /// <summary>
        /// A munkamenet egyedi azonosítója.
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }

        /// <summary>
        /// Annak az asztalnak az egyedi azonosítója.
        /// </summary>
        /// <example>1</example>
        public int TableId { get; set; }

        /// <summary>
        /// A munkamenet megnyitásának időpontja.
        /// </summary>
        public DateTime OpenedAt { get; set; }

        /// <summary>
        /// A munkamenet lezárásának időpontja.
        /// </summary>
        /// <example>null</example>
        public DateTime? ClosedAt { get; set; }

        /// <summary>
        /// A munkamenet során leadott összes rendelés listája.
        /// </summary>
        public List<OrderResponseDto> Orders { get; set; } = [];
    }
}
