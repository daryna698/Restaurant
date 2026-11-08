using Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Infrastructure.Persistence.Queries;
using Application.Common.Interfaces.Repositories;
using Application.Common.Interfaces.Queries;


namespace Infrastructure.Persistence;

public static class ConfigurePersistenceServices
{
    public static void AddPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
                               ?? configuration.GetSection("ConnectionStrings:DefaultConnection").Value;
        
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseNpgsql(connectionString));
        services.AddScoped<IDishQueries, DishQueries>();
        services.AddScoped<IDishRepository, DishRepository>(); 
    }
}