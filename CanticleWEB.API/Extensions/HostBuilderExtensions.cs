using CanticleWEB.Infrastructure.Logging;
using Microsoft.Extensions.Hosting;
using Serilog;

namespace CanticleWEB.API.Extensions;

public static class HostBuilderExtensions
{
    public static WebApplicationBuilder AddSerilog(
        this WebApplicationBuilder builder)
    {
        SerilogConfiguration.ConfigureSerilog(builder.Configuration);
        builder.Host.UseSerilog();
        return builder;
    }
}
