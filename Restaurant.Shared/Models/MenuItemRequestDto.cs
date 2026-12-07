using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Étlap tétel létrehozásához és módosításához használt kérés DTO.
    /// </summary>
    public class MenuItemRequestDto
    {
        /// <summary>
        /// Annak az étlap kategóriának az egyedi azonosítója, amelybe a tétel tartozik.
        /// </summary>
        /// <example>2</example>
        public int CategoryId { get; set; }

        /// <summary>
        /// Az étel vagy ital neve.
        /// </summary>
        /// <example>Rántott csirkemell hasábburgonyával</example>
        /// 
        [MaxLength(150)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Az étel vagy ital rövid leírása.
        /// </summary>
        /// <example>Frissen sült, ropogós bundás csirkemell filé fűszeres hasábburgonyával.</example>
        /// 
        [MaxLength(500)]
        public string Description { get; set; } = null!;

        /// <summary>
        /// A tétel egységára forintban (pozitív egész szám).
        /// </summary>
        /// <example>3690</example>
        public int Price { get; set; }

        /// <summary>
        /// Jelzi, hogy a tétel jelenleg elérhető és rendelhető-e az étlapon.
        /// </summary>
        /// <example>true</example>
        public bool IsAvailable { get; set; }
    }
}
