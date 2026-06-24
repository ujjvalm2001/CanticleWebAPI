using CanticleWEB.API.Extensions;
using CanticleWEB.API.Middlewares;
using CanticleWEB.Infrastructure.Logging;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

// Logging
SerilogConfiguration.ConfigureSerilog(builder.Configuration);
builder.Host.UseSerilog();

// Register layers
builder.Services.AddApiServices(builder.Configuration);
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);

builder.WebHost.UseUrls(
    "http://0.0.0.0:5219",  
    "https://0.0.0.0:7134"  
);
var app = builder.Build();

// Middleware
app.UseMiddleware<ExceptionMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();


    app.UseSwagger();
    app.UseSwaggerUI();


//app.UseHttpsRedirection();
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}
app.UseCors("AllowSpecificOrigins");
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
