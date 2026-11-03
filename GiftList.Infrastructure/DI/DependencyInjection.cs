using System.Security.Cryptography;
using Amazon.S3;
using GiftList.Application.Common.Abstractions.Services.Audit;
using GiftList.Application.Common.Abstractions.Services.Auth;
using GiftList.Application.Common.Abstractions.Services.Email;
using GiftList.Application.Common.Abstractions.Services.Notifications;
using GiftList.Application.Common.Abstractions.Services.OTP;
using GiftList.Application.Common.Abstractions.Services.Recommendations;
using GiftList.Application.Common.Abstractions.Services.Sms;
using GiftList.Application.Common.Abstractions.Services.Storage;
using GiftList.Application.Common.Abstractions.Users;
using GiftList.Application.Common.Managers;
using GiftList.Domain.Common.Options;
using GiftList.Infrastructure.Contexts;
using GiftList.Infrastructure.Managers;
using GiftList.Infrastructure.Services.Audit;
using GiftList.Infrastructure.Services.Auth;
using GiftList.Infrastructure.Services.Email;
using GiftList.Infrastructure.Services.Notifications;
using GiftList.Infrastructure.Services.Recommendations;
using GiftList.Infrastructure.Services.OTP;
using GiftList.Infrastructure.Services.Sms;
using GiftList.Infrastructure.Services.Storage;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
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
        services.AddMlRecommendationClient();
        services.AddAsymmetricAuthentication(configuration);
        // Every endpoint requires a logged-in caller unless it is explicitly marked [AllowAnonymous]
        services.AddAuthorization(options =>
        {
            options.FallbackPolicy = new AuthorizationPolicyBuilder()
                .RequireAuthenticatedUser()
                .Build();
        });
        return services;
    }

    private static void AddOptions(this IServiceCollection services, IConfiguration configuration)
    {
         var jwtOptions = configuration.GetSection(nameof(JwtOptions)).Get<JwtOptions>()!;
         services.AddSingleton(jwtOptions);
        // services.Configure<EncryptionOptions>(configuration.GetSection(nameof(EncryptionOptions)));
         services.Configure<ExternalAuthOptions>(configuration.GetSection(nameof(ExternalAuthOptions)));
         services.Configure<S3Options>(configuration.GetSection(S3Options.SectionName));
         var emailOptions = configuration.GetSection(EmailOptions.SectionName).Get<EmailOptions>() ?? new EmailOptions();
         services.AddSingleton(emailOptions);
         var redisOptions = configuration.GetSection("Redis").Get<RedisOptions>()!;
         services.AddSingleton(redisOptions);
         services.Configure<MlServiceOptions>(configuration.GetSection(MlServiceOptions.SectionName));
    }

    private static void AddMlRecommendationClient(this IServiceCollection services)
    {
        services.AddHttpClient<IRecommendationService, MlRecommendationService>((sp, client) =>
        {
            var opts = sp.GetRequiredService<IOptions<MlServiceOptions>>().Value;

            // Left unset when not configured; MlRecommendationService then fails fast with 503
            if (Uri.TryCreate(opts.BaseUrl.TrimEnd('/') + "/", UriKind.Absolute, out var baseUri))
                client.BaseAddress = baseUri;

            if (!string.IsNullOrWhiteSpace(opts.ApiKey))
                client.DefaultRequestHeaders.Add("X-API-Key", opts.ApiKey);

            client.Timeout = TimeSpan.FromSeconds(opts.TimeoutSeconds > 0 ? opts.TimeoutSeconds : 30);
        });
    }

    private static void AddSingletonServices(this IServiceCollection services)
    {
        services.TryAddSingleton<IPasswordService, PasswordService>();
        services.TryAddSingleton<IJwtTokenService, JwtTokenService>();
        
        services.AddSingleton<IAmazonS3>(sp =>
        {
            var opts = sp.GetRequiredService<IOptions<S3Options>>().Value;
            return new AmazonS3Client(
                opts.AccessKey,
                opts.SecretKey,
                Amazon.RegionEndpoint.GetBySystemName(opts.Region));
        });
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
        services.AddScoped<INotificationService, NotificationService>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<IS3StorageService, S3StorageService>();
        // services.AddScoped<IEmailService, SmtpEmailService>();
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
    
    private static void AddAsymmetricAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var jwtOptions = configuration.GetSection(nameof(JwtOptions)).Get<JwtOptions>()!;
        byte[] publicKeyBytes = Convert.FromBase64String(jwtOptions.PublicKey);
        RSA rsaPublicKey = RSA.Create();
        rsaPublicKey.ImportSubjectPublicKeyInfo(publicKeyBytes, out _);
        var issuerSigningKey = new RsaSecurityKey(rsaPublicKey);

        services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = jwtOptions.Issuer,
                    ValidAudience = jwtOptions.Audience,
                    IssuerSigningKey = issuerSigningKey,
                    ClockSkew = TimeSpan.Zero
                };
            });
    }
}