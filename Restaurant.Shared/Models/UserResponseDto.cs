using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.Shared.Models
{
    public class UserResponseDto
    {
        public required string Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string AuthToken { get; set; } = null!;
    }
}
