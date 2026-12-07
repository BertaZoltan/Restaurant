using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Restaurant.Shared.Models
{
    /// <summary>
    /// Személyzeti felhasználó bejelentkezéséhez használt kérés (DTO).
    /// </summary>
    public class UserRequestDto
    {
        /// <summary>
        /// A személyzeti felhasználó regisztrált e-mail címe.
        /// </summary>
        /// <example>pincer@etterem.hu</example>
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        /// <summary>
        /// A személyzeti felhasználó jelszava.
        /// </summary>
        /// <example>Jelszo123!</example>
        [Required]
        public string Password { get; set; } = null!;
    }
}
