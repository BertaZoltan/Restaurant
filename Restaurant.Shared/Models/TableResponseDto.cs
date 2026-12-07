using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Egy éttermi asztalt reprezentáló válasz (DTO).
    /// </summary>
    public class TableResponseDto
    {
        /// <summary>
        /// Az asztal egyedi azonosítója.
        /// </summary>
        /// <example>1</example>
        public int Id { get; set; }

        /// <summary>
        /// Az asztal egyedi neve.
        /// </summary>
        /// <example>1-es asztal</example>
        public string Name { get; set; } = null!;

        /// <summary>
        /// Az asztalhoz tartozó egyedi azonosító.
        /// </summary>
        /// <example>TBL94X</example>
        public string TableCode { get; set; } = null!;

        /// <summary>
        /// Jelzi, hogy az asztal jelenleg nyitva van-e.
        /// </summary>
        /// <example>true</example>
        public bool IsOpen { get; set; }

        /// <summary>
        /// Az asztal aktuálisan nyitott munkamenetének adatai és rendelései.
        /// </summary>
        public TableSessionResponseDto? CurrentSession { get; set; }
    }
}
