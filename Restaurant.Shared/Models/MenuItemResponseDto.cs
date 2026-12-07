using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Étlap tételt reprezentáló válasz DTO.
    /// </summary>
    public class MenuItemResponseDto
    {
        /// <summary>
        /// Az étlap tétel egyedi azonosítója.
        /// </summary>
        /// <example>3</example>
        public int Id { get; set; }

        /// <summary>
        /// Az étel vagy ital neve.
        /// </summary>
        /// <example>Rántott csirkemell hasábburgonyával</example>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Az étel vagy ital rövid leírása.
        /// </summary>
        /// <example>Frissen sült, ropogós bundás csirkemell filé fűszeres hasábburgonyával.</example>
        public string Description { get; set; } = null!;

        /// <summary>
        /// A tétel egységára forintban.
        /// </summary>
        /// <example>3690</example>
        public int Price { get; set; }

        /// <summary>
        /// Jelzi, hogy a tétel jelenleg elérhető és rendelhető-e az étlapon.
        /// </summary>
        /// <example>true</example>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Annak az étlap kategóriának a neve, amelybe a tétel tartozik.
        /// </summary>
        /// <example>Főételek</example>
        public string CategoryName { get; set; } = null!;
    }
}
