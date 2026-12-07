using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Restaurant.DataAccess.Models
{
    public class User : IdentityUser
    {
        [MaxLength(255)]
        public string Name { get; set; } = null!;
        //public Guid? RefreshToken { get; set; }
    }
}