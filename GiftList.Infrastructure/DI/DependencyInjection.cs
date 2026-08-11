using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Services.Email;
using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Application.Common.Abstractions.Services.Sms;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Application.Common.Managers;
using GiftList.Domain.Common.Options;
using GiftList.Infrastructure.Contexts;
using GiftList.Infrastructure.Managers;
using GiftList.Infrastructure.Services.Auth;
using GiftList.Infrastructure.Services.Email;
using GiftList.Infrastructure.Services.OTP;
using GiftList.Infrastructure.Services.Sms;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using StackExchange.Redis;

namespace GiftList.Infrastructure.DI;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions(configuration);
        services.AddSingletonServices();
        services.AddScopedServices();
        services.AddRedisConnection(configuration);
        services.AddDataProtection();
        services.AddHttpClient("Google");
        // services.AddAsymmetricAuthentication(configuration);
        // services.AddAuthorization();
        return services;
    }

    private static void AddOptions(this IServiceCollection services, IConfiguration configuration)
    {
         var jwtOptions = configuration.GetSection(nameof(JwtOptions)).Get<JwtOptions>()!;
         services.AddSingleton(jwtOptions);
        // services.Configure<EncryptionOptions>(configuration.GetSection(nameof(EncryptionOptions)));
         services.Configure<ExternalAuthOptions>(configuration.GetSection(nameof(ExternalAuthOptions)));
        // services.Configure<S3Options>(configuration.GetSection(S3Options.SectionName));
         var emailOptions = configuration.GetSection(EmailOptions.SectionName).Get<EmailOptions>() ?? new EmailOptions();
         services.AddSingleton(emailOptions);
         var redisOptions = configuration.GetSection("Redis").Get<RedisOptions>()!;
         services.AddSingleton(redisOptions);
    }

    private static void AddSingletonServices(this IServiceCollection services)
    {
        services.TryAddSingleton<IPasswordService, PasswordService>();
        services.TryAddSingleton<IJwtTokenService, JwtTokenService>();
    }

    private static void AddScopedServices(this IServiceCollection services)
    {
        services.AddScoped<IUserContext, UserContext>();
        services.AddScoped<IRedisManager, RedisManager>();
        services.AddScoped<IOtpService, OtpService>();
        services.AddScoped<ISmsSender, LoggingSmsSender>();
        services.AddScoped<IExternalAuthStateProtector, ExternalAuthStateProtector>();
        services.AddScoped<IGoogleAuthService, GoogleAuthService>();
        services.AddScoped<IEmailService, SmtpEmailService>();
        //services.AddScoped<IEmailService, LoggingEmailSender>();
        services.AddScoped<IEmailVerificationService, EmailVerificationService>();
        // services.AddScoped<IEmailService, SmtpEmailService>();
        // services.AddScoped<IS3StorageService, S3StorageService>();
    }
    
    private static void AddRedisConnection(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<IConnectionMultiplexer>(sp =>
        {
            var redisOptions = sp.GetRequiredService<RedisOptions>();
            var configOptions = new ConfigurationOptions
            {
                EndPoints = { redisOptions.ConnectionString },
                Password = redisOptions.Password,
                AbortOnConnectFail = true,
                ConnectTimeout = 2000,
                SyncTimeout = 2000,
                ConnectRetry = 1,
                ReconnectRetryPolicy = new ExponentialRetry(1000),
                KeepAlive = 60
            };
            return ConnectionMultiplexer.Connect(configOptions);
        });
    }
}