using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Restaurant.DataAccess;
using Restaurant.DataAccess.Models;
using Restaurant.DataAccess.Services;


var host = Host.CreateDefaultBuilder(args)
                .ConfigureAppConfiguration((_, config) =>
                {
                    config.AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);
                    config.AddUserSecrets<Program>();
                })
                .ConfigureServices((hostContext, services) =>
                {
                    services.AddDataAccess(hostContext.Configuration);
                }).Build();

await host.StartAsync();

using (var scope = host.Services.CreateScope())
{
    var config = host.Services.GetRequiredService<IConfiguration>();
    var context = scope.ServiceProvider.GetRequiredService<RestaurantDbContext>();
    
    DbInitializer.Initialize(context);
}

#region MenuItems



#endregion

#region Orders



#endregion

#region Tables



#endregion