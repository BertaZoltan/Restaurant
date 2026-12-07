using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    public interface IUsersService
    {
        Task<(string AuthToken, User User)> LoginAsync(string email, string password);
        Task LogoutAsync();
        string? GetCurrentUserId();
        Task<User?> GetCurrentUserAsync();
    }
}
