using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    public interface IMenuItemsService
    {
        Task<IReadOnlyCollection<MenuItem>> GetAvailableMenuItemsAsync(string? category = null);
        Task<IReadOnlyCollection<MenuItem>> GetUnavailableMenuItemsAsync(string? category = null);
        Task<MenuItem> GetMenuItemByIdAsync(int id);
        Task AddAsync(MenuItem menuItem);
        Task UpdateAsync(MenuItem menuItem);
        Task DeleteAsync(int id);

    }
}
