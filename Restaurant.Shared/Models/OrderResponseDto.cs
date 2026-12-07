using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Egy leadott rendelést reprezentáló válasz (DTO).
    /// </summary>
    public class OrderResponseDto
    {
        /// <summary>
        /// A rendelés egyedi azonosítója.
        /// </summary>
        /// <example>5</example>
        public int Id { get; set; }

        /// <summary>
        /// Annak az asztali munkamenetnek az azonosítója, amelyhez a rendelés tartozik.
        /// </summary>
        /// <example>1</example>
        public int TableSessionId { get; set; }

        /// <summary>
        /// Annak az asztalnak a neve, amelyről a rendelést leadták.
        /// </summary>
        /// <example>1-es asztal</example>
        public string TableName { get; set; } = null!;

        /// <summary>
        /// A rendelés leadásának pontos időpontja.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// A rendelés aktuális állapota.
        /// </summary>
        public OrderStatus Status { get; set; }

        /// <summary>
        /// A rendelés elutasításának indoklása, amennyiben a személyzet elutasította azt.
        /// </summary>
        /// <example>Az egyik kiválasztott tétel alapanyaga elfogyott.</example>
        [MaxLength(500)]
        public string? RejectionReason { get; set; }

        /// <summary>
        /// A rendelésben szereplő tételek listája.
        /// </summary>
        public List<OrderItemResponseDto> OrderItems { get; set; } = [];
    }
}
