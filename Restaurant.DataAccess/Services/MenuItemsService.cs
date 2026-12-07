using Microsoft.EntityFrameworkCore;
using Restaurant.DataAccess.Exceptions;
using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    internal class MenuItemsService : IMenuItemsService
    {
        private readonly RestaurantDbContext _context;

        public MenuItemsService(RestaurantDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(MenuItem menuItem)
        {
            menuItem.IsAvailable = true;

            try
            {
                await _context.MenuItems.AddAsync(menuItem);
                await _context.SaveChangesAsync();
            }
            catch(DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to create menu item.", ex);
            }  
        }

        public async Task DeleteAsync(int id)
        {
            var menuItem = await GetMenuItemByIdAsync(id);

            menuItem.DeletedAt = DateTime.UtcNow;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to delete menu item.", ex);
            }
        }

        public async Task<IReadOnlyCollection<MenuItem>> GetAvailableMenuItemsAsync(string? category = null)
        {
            var query = _context.MenuItems.Where(m => !m.DeletedAt.HasValue && m.IsAvailable);

            if(category is null)
            {
                return await query.ToListAsync();
            }


            return await query.Where(m => m.Category.Name == category).ToListAsync();
        }

        public async Task<MenuItem> GetMenuItemByIdAsync(int id)
        {
            var menuItem = await _context.MenuItems.FirstOrDefaultAsync(m => m.Id == id && !m.DeletedAt.HasValue);

            if(menuItem is null)
            {
                throw new EntityNotFoundException(nameof(MenuItem));
            }

            return menuItem;
        }

        public async Task<IReadOnlyCollection<MenuItem>> GetUnavailableMenuItemsAsync(string? category = null)
        {
            var query = _context.MenuItems.Where(m => !m.DeletedAt.HasValue && !m.IsAvailable);

            if (category is null)
            {
                return await query.ToListAsync();
            }


            return await query.Where(m => m.Category.Name == category).ToListAsync();
        }

        public async Task UpdateAsync(MenuItem menuItem)
        {
            var existingMenuItem = await GetMenuItemByIdAsync(menuItem.Id);

            existingMenuItem.Name = menuItem.Name;
            existingMenuItem.Description = menuItem.Description;
            existingMenuItem.Price = menuItem.Price;
            existingMenuItem.CategoryId = menuItem.CategoryId;
            existingMenuItem.IsAvailable = menuItem.IsAvailable;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex)
            {
                throw new SaveFailedException("Failed to update menu item.", ex);
            }
        }
    }
}
