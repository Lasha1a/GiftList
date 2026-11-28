using GiftList.Domain.Common.Options;
using GiftList.Infrastructure.Jobs;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Authorization;

namespace GiftList.Api.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.ConfigureCors();
        
        services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(
                    new System.Text.Json.Serialization.JsonStringEnumConverter()));
        
        services.AddOpenApi();
        services.AddPermissionAuthorization();
        services.Configure<ProductionUrl>(configuration.GetSection(nameof(ProductionUrl)));
        
        return services;
    }

    private static void AddPermissionAuthorization(this IServiceCollection services)
    {
        /*services.AddSingleton<IAuthorizationPolicyProvider, PermissionPolicyProvider>();
        services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();*/
    }

    private static void ConfigureCors(this IServiceCollection services)
    {
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", b =>
                b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());
        });
    }
    
    public static IServiceCollection AddHangfireJobs(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHangfire(config => config
            .UsePostgreSqlStorage(options =>
                options.UseNpgsqlConnection(configuration.GetConnectionString("DefaultConnection"))));

        services.AddHangfireServer();
        services.AddScoped<EventReminderJob>();

        return services;
    }
}