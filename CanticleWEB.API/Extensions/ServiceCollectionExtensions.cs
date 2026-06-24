using CanticleWEB.API.Filters;
using CanticleWEB.Application.Common;
using CanticleWEB.Application.Interfaces;
using CanticleWEB.Application.Interfaces.FieldOfficer;
using CanticleWEB.Application.Interfaces.FieldOfficer.Dashboard;
using CanticleWEB.Application.Interfaces.FieldOfficer.Master;
using CanticleWEB.Application.Interfaces.FieldOfficer.Transaction;
using CanticleWEB.Application.Services;
using CanticleWEB.Application.Services.FieldOfficer;
using CanticleWEB.Application.Services.FieldOfficer.Dashboard;
using CanticleWEB.Application.Services.FieldOfficer.Master;
using CanticleWEB.Application.Services.FieldOfficer.Transaction;
using CanticleWEB.Infrastructure.Data;
using CanticleWEB.Infrastructure.Repositories;
using CanticleWEB.Infrastructure.Repositories.FieldOfficer;
using CanticleWEB.Infrastructure.Repositories.FieldOfficer.Dashboard;
using CanticleWEB.Infrastructure.Repositories.FieldOfficer.Master;
using CanticleWEB.Infrastructure.Repositories.FieldOfficer.Transaction;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.OpenApi.Models;

namespace CanticleWEB.API.Extensions;

public static class ServiceCollectionExtensions
{
    // ---------------- API Layer ----------------
    public static IServiceCollection AddApiServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddControllers(options =>
        {
            options.Filters.Add<ValidationFilter>();
        });

        services.AddEndpointsApiExplorer();

        services
            .AddFluentValidationAutoValidation()
            .AddFluentValidationClientsideAdapters();

        services.AddCorsPolicy(configuration);
        services.AddGlobalHttpClientTimeout();
        services.AddJwtAuthentication(configuration);

        services.AddSwaggerDocumentation();

        return services;
    }

    // ---------------- Application Layer ----------------
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ICompanyService, CompanyService>();
        services.AddScoped<IBranchService, BranchService>();
        services.AddScoped<IUnitService, UnitService>();
        services.AddScoped<IFoService, FoService>();
        services.AddScoped<IMasterService, MasterService>();
        services.AddScoped<IIndentService,IndentService>();
        services.AddScoped<IIndentDashBoardService, IndentDashBoardService>();
        services.AddScoped<EmailHelper, EmailHelper>();
        return services;
    }

    // ---------------- Infrastructure Layer ----------------
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddScoped<DapperContext>();

        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<ICompanyRepository, CompanyRepository>();
        services.AddScoped<IBranchRepository, BranchRepository>();
        services.AddScoped<IUnitRepository, UnitRepository>();
        services.AddScoped<IFoRepository, FoRepository>();
        services.AddScoped<IMasterRepository, MasterRepository>();
        services.AddScoped<IIndentRepository, IndentRepository>();
        services.AddScoped<IIndentDashBoardRepository, IndentDashBoardRepository>();  
        services.Configure<JwtSettings>(
            configuration.GetSection("Jwt"));

        services.AddSingleton(res =>
            res.GetRequiredService<Microsoft.Extensions.Options.IOptions<JwtSettings>>().Value);

        return services;
    }

    // ---------------- Swagger ----------------
    private static IServiceCollection AddSwaggerDocumentation(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "CanticleWEB API",
                Version = "v1"
            });

            c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.Http,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "Enter token as: Bearer {your JWT token}"
            });

            c.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    Array.Empty<string>()
                }
            });
        });

        return services;
    }
}
