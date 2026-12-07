using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Restaurant.DataAccess.Models;
using Restaurant.DataAccess.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Restaurant.DataAccess
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddDataAccess(this IServiceCollection services, IConfiguration config)
        {
            var connectionString = config.GetConnectionString("DefaultConnection");
            services.AddDbContext<RestaurantDbContext>(options => options
                .UseSqlServer(connectionString)
                .UseLazyLoadingProxies()
            );

            services.AddScoped<IMenuItemsService, MenuItemsService>();
            services.AddScoped<IOrdersService, OrdersService>();
            services.AddScoped<ITablesService, TablesService>();
            services.AddScoped<IUsersService, UsersService>();
            services.AddScoped<ICategoriesService, CategoriesService>();

            services.AddIdentity<User, UserRole>(options =>
            {
                options.Password.RequiredLength = 6;

                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.AllowedForNewUsers = true;
                options.User.RequireUniqueEmail = true;
            })
           .AddEntityFrameworkStores<RestaurantDbContext>()
           .AddDefaultTokenProviders();


            return services;
        }
    }
}
