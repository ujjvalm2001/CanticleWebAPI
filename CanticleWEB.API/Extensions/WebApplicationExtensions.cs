using CanticleWEB.API.Middlewares;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

namespace CanticleWEB.API.Extensions;

public static class WebApplicationExtensions
{
    public static WebApplication UseApiPipeline(this WebApplication app)
    {
        app.UseMiddleware<ExceptionMiddleware>();
        app.UseMiddleware<RequestResponseLoggingMiddleware>();

        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
        }

        //  app.UseHttpsRedirection();
        if (!app.Environment.IsDevelopment())
        {
            app.UseHttpsRedirection();
        }
        app.UseCors("AllowSpecificOrigins");
        app.UseAuthentication();
        app.UseAuthorization();

        app.MapControllers();

        app.MapHealthChecks();

        return app;
    }

    private static void MapHealthChecks(this WebApplication app)
    {
        app.Map("/health/live", () =>
            Results.Ok(new { status = "live" }))
            .WithName("HealthLive");

        app.Map("/health/ready", () =>
            Results.Ok(new { status = "ready" }))
            .WithName("HealthReady");
    }
}
