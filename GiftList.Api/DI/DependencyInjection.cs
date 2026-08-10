using GiftList.Domain.Common.Options;
using Microsoft.AspNetCore.Authorization;

namespace GiftList.Api.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddApi(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpContextAccessor();
        services.ConfigureCors();
        services.AddControllers();
        services.AddOpenApi();
        services.AddPermissionAuthorization();
        services.Configure<ProductionUrl>(configuration.GetSection(nameof(ProductionUrl)));
        
        services.AddControllers()
            .AddJsonOptions(options =>
                options.JsonSerializerOptions.Converters.Add(
                    new System.Text.Json.Serialization.JsonStringEnumConverter()));
        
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
}