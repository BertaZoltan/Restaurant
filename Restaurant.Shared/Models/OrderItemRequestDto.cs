using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Egy rendelési tétel létrehozásához használt kérés (DTO).
    /// </summary>
    public class OrderItemRequestDto
    {
        /// <summary>
        /// A megrendelni kívánt étlap tétel egyedi azonosítója.
        /// </summary>
        /// <example>3</example>
        public int MenuItemId { get; set; }

        /// <summary>
        /// A rendelt adagok mennyisége (legalább 1, legfeljebb 20).
        /// </summary>
        /// <example>2</example>
        public int Quantity { get; set; }

        /// <summary>
        /// A tételhez fűzött opcionális egyedi megjegyzés vagy kérés a konyha felé.
        /// </summary>
        /// <example>Hagyma nélkül kérem</example>
        public string? Note { get; set; }
    }
}
