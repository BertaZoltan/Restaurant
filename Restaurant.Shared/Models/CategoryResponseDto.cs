using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Étlap kategóriát reprezentáló válasz DTO.
    /// </summary>
    public class CategoryResponseDto
    {
        /// <summary>
        /// A kategória egyedi azonosítója.
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// A kategória megjelenítendő neve.
        /// </summary>
        public string Name { get; set; } = null!;
    }
}
