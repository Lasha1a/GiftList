using GiftList.Application.Common.Abstractions.AICatalog;
using GiftList.Application.Common.Abstractions.Repositories;
using GiftList.Application.Common.Abstractions.Seeders;
using GiftList.Persistence.DataBases.Context;
using GiftList.Persistence.Repositories;
using GiftList.Persistence.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace GiftList.Persistence.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddPersistence(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext<AppDbContext>(options =>
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));
         
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));
        
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        
        services.AddScoped<IStaffSeedService, StaffSeedService>();
        services.AddScoped<CategorySeedService>();
        services.AddScoped<IAiCatalogReader, AiCatalogReader>();
        
        return services;
    }
}               