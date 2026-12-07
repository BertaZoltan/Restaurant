using Restaurant.DataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess.Services
{
    public interface ICategoriesService
    {
        Task<IReadOnlyCollection<Category>> GetAllCategoriesAsync();
    }
}
