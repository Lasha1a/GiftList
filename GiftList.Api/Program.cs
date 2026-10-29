using GiftList.Api.DI;
using GiftList.Application.Common.Abstractions.Seeders;
using GiftList.Application.DI;
using GiftList.Infrastructure.DI;
using GiftList.Infrastructure.Jobs;
using GiftList.Persistence.DataBases.Context;
using GiftList.Persistence.DI;
using GiftList.Persistence.Services;
using Hangfire;
using Microsoft.EntityFrameworkCore;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", Serilog.Events.LogEventLevel.Warning)
    .MinimumLevel.Override("Microsoft.Hosting.Lifetime", Serilog.Events.LogEventLevel.Information)
    .Enrich.FromLogContext()
    .WriteTo.Console(outputTemplate: "[{Timestamp:HH:mm:ss} {Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}")
    .WriteTo.File(
        path: "logs/giftlist-.log",
        rollingInterval: RollingInterval.Day,
        outputTemplate: "[{Timestamp:yyyy-MM-dd HH:mm:ss} {Level:u3}] {SourceContext} {Message:lj}{NewLine}{Exception}")
    .CreateLogger();

try
{
    Log.Information("Starting GiftList API");
    var builder = WebApplication.CreateBuilder(args);

    builder.Configuration.AddEnvironmentVariables();
    builder.Host.UseSerilog();
    builder.WebHost.UseUrls("http://0.0.0.0:8080");

    builder.Services
        .AddApi(builder.Configuration)
        .AddHangfireJobs(builder.Configuration)
        .AddPersistence(builder.Configuration)
        .AddApplication()
        .AddInfrastructure(builder.Configuration);

    var app = builder.Build();
    app.UseCorePipeline();

    var applyMigrationsOnStartup = builder.Configuration.GetValue<bool>("DatabaseSettings:ApplyMigrationsOnStartup");
    if (applyMigrationsOnStartup)
    {
        using var scope = app.Services.CreateScope();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        try
        {
            logger.LogInformation("Applying database migrations...");
            var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            await dbContext.Database.MigrateAsync();
            logger.LogInformation("Database migrations completed successfully.");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while applying database migrations.");
            if (!app.Environment.IsProduction())
                throw;
        }
    }
    else
    {
        app.Logger.LogInformation("Skipping database migrations (ApplyMigrationsOnStartup is false).");
    }

    using (var scope = app.Services.CreateScope())
    {
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<Program>>();
        try
        {
            var seeder = scope.ServiceProvider.GetRequiredService<IStaffSeedService>();
            await seeder.SeedAsync();
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "An error occurred while seeding staff.");
            if (!app.Environment.IsProduction())
                throw;
        }
    }

    using (var scope = app.Services.CreateScope())
    {
        var seeder = scope.ServiceProvider.GetRequiredService<CategorySeedService>();
        await seeder.SeedAsync();
    }

    // Hangfire dashboard + recurring reminder job
    app.UseHangfireDashboard("/hangfire");

    RecurringJob.AddOrUpdate<EventReminderJob>(
        EventReminderJob.RecurringJobId,
        job => job.ExecuteAsync(CancellationToken.None),
        Cron.Daily(8));

    app.MapGet("/health", () => "OK").AllowAnonymous();
    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "GiftList API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}