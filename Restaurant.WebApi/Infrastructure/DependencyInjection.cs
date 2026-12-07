using Mapster;
using MapsterMapper;
using System.Reflection;

namespace Restaurant.WebApi.Infrastructure
{
    /// <summary>
    /// A Web API réteg függőségi befecskendezés bővítőmetódusait tartalmazó osztály.
    /// </summary>
    public static class DependencyInjection
    {
        /// <summary>
        /// Regisztrálja és konfigurálja a Mapster objektum-leképező szolgáltatást a függőségi tárolóban.
        /// </summary>
        /// <param name="services">A szolgáltatásgyűjtemény, amelyhez a Mapster hozzáadásra kerül.</param>
        /// <returns>A frissített <see cref="IServiceCollection"/> példány.</returns>
        public static IServiceCollection AddMapster(this IServiceCollection services)
        {
            var config = TypeAdapterConfig.GlobalSettings;

            // Require a matching source member for every destination member
            config.Default.RequireDestinationMemberSource(true);

            // Collect the mapping rules from the IRegister implementations of the assembly
            config.Scan(Assembly.GetExecutingAssembly());

            // Validate mapping config (optional)
            config.Compile();

            // Add mapping config
            services.AddSingleton(config);
            services.AddScoped<IMapper, ServiceMapper>();

            return services;
        }
    }
}
