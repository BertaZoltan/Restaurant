using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Asztal létrehozásához és módosításához használt kérés (DTO).
    /// </summary>
    public class TableRequestDto
    {
        /// <summary>
        /// Az asztal egyedi neve.
        /// </summary>
        /// <example>1-es asztal</example>
        /// 
        [MaxLength(100)]
        public string Name { get; set; } = null!;

        /// <summary>
        /// Az asztalhoz tartozó azonosító.
        /// </summary>
        /// <example>TBL94X</example>
        public string TableCode { get; set; } = null!;
    }
}
