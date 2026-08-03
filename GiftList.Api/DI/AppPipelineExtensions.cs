using GiftList.Api.Common.Middlewares;
using GiftList.Domain.Common.Options;
using Scalar.AspNetCore;

namespace GiftList.Api.DI;

public static class AppPipelineExtensions
{
    public static WebApplication UseCorePipeline(this WebApplication app)
    {
        app.UseForwardedHeaders();
        app.UseHttpsRedirection();
        app.UseCors("AllowAll");
        app.UseMiddleware<ExceptionHandlingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
            app.MapScalarApiReference(options =>
            {
                options.WithTitle("GiftList API").WithTheme(ScalarTheme.Mars);
            });
        }
        else
        {
            app.UseHsts();
            app.MapOpenApi();

            var productionUrl = app.Configuration.GetSection(nameof(ProductionUrl)).Get<ProductionUrl>();
            var servers = new List<ScalarServer> { new(productionUrl!.Path) };

            app.MapScalarApiReference("/scalar", options =>
            {
                options.Title = "GiftList API";
                options.Theme = ScalarTheme.Mars;
                options.Servers = servers;
            });
        }

        app.UseAuthentication();
        app.UseAuthorization();
        app.MapControllers();

        return app;
    }
}