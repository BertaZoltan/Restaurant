using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Sikeres bejelentkezést követően visszaadott (DTO).
    /// </summary>
    public class UserResponseDto
    {
        /// <summary>
        /// A felhasználó egyedi azonosítója.
        /// </summary>
        public string Id { get; set; } = null!;

        /// <summary>
        /// A személyzeti felhasználó neve.
        /// </summary>
        /// <example>Kovács János</example>
        public string Name { get; set; } = null!;

        /// <summary>
        /// A felhasználó regisztrált e-mail címe.
        /// </summary>
        /// <example>pincer@etterem.hu</example>
        public string Email { get; set; } = null!;

        /// <summary>
        /// A további védett API hívások hitelesítéséhez használt JWT Bearer token.
        /// </summary>
        public string AuthToken { get; set; } = null!;
    }
}
