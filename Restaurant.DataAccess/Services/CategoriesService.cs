using Microsoft.EntityFrameworkCore;
using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    public class CategoriesService : ICategoriesService
    {
        private readonly RestaurantDbContext _context;
        public CategoriesService(RestaurantDbContext context)
        {
            _context = context;
        }
        public async Task<IReadOnlyCollection<Category>> GetAllCategoriesAsync()
        {
            return await _context.Categories
                .AsNoTracking()
                .OrderBy(c => c.Id)
                .ToListAsync();
        }
    }
}
