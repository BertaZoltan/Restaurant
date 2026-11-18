using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Restaurant.DataAccess.Services;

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

            /*services.AddScoped<IMoviesService, MoviesService>();
            services.AddScoped<IRoomsService, RoomsService>();
            services.AddScoped<IScreeningsService, ScreeningsService>();
            services.AddScoped<IReservationsService, ReservationsService>();
            services.AddScoped<IUsersService, UsersService>();*/

            services.AddScoped<IMenuItemsService, MenuItemsService>();
            services.AddScoped<IOrdersService, OrdersService>();
            services.AddScoped<ITablesService, TablesService>();



            return services;
        }
    }
}
