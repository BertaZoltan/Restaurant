using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Egy leadott rendeléshez tartozó tételt reprezentáló válasz (DTO).
    /// </summary>
    public class OrderItemResponseDto
    {
        /// <summary>
        /// A rendelési tétel egyedi azonosítója.
        /// </summary>
        /// <example>12</example>
        public int Id { get; set; }

        /// <summary>
        /// A megrendelt étlap tétel egyedi azonosítója.
        /// </summary>
        /// <example>3</example>
        public int MenuItemId { get; set; }

        /// <summary>
        /// A megrendelt étlap tétel neve.
        /// </summary>
        /// <example>Rántott csirkemell hasábburgonyával</example>
        public string MenuItemName { get; set; } = null!;

        /// <summary>
        /// A rendelt adagok mennyisége.
        /// </summary>
        /// <example>2</example>
        public int Quantity { get; set; }

        /// <summary>
        /// A tétel rögzített egységára forintban.
        /// </summary>
        /// <example>3690</example>
        public int UnitPrice { get; set; }

        /// <summary>
        /// A tételhez fűzött opcionális egyedi megjegyzés a konyha felé.
        /// </summary>
        /// <example>Hagyma nélkül kérem</example>
        public string? Note { get; set; }
    }
}
