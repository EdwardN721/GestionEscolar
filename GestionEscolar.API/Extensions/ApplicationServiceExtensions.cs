using FluentValidation;
using GestionEscolar.Business.Interfaces;
using GestionEscolar.Business.Services;
using GestionEscolar.Business.Validators;
using GestionEscolar.Infrastructure.Data;
using GestionEscolar.Infrastructure.Interceptors;
using GestionEscolar.Infrastructure.Repositories;
using GestionEscolar.Infrastructure.Services;
using GestionEscolar.Model.Interfaces;
using GestionEscolar.Model.Interfaces.Services;
using Microsoft.EntityFrameworkCore;

namespace GestionEscolar.API.Extensions;

public static class ApplicationServiceExtensions
{
    public static IServiceCollection AddValidationServices(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<CrearAlumnoValidator>();
        
        return services;
    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddScoped<IBlobStorageService, AzureBlobStorageService>();
        services.AddSingleton<IServiceBusService, AzureServiceBusService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<ICatalogoService, CatalogoServicioService>();
        services.AddScoped<IAlumnosService, AlumnoService>();
        services.AddScoped<ISolicitudService, SolicitudService>();
        services.AddScoped<IDocumentoService, DocumentoService>();
        
        return services;
    }

    public static IServiceCollection AddCorsExtension(this IServiceCollection services, IConfiguration configuration)
    {
        var frontendUrl = configuration.GetValue<string>("FrontendUrl") ?? "http://localhost:4200";

        services.AddCors(options =>
        {
            options.AddPolicy("AllowFrontend",
                policy =>
                {
                    policy.WithOrigins(frontendUrl)
                        .AllowAnyHeader()
                        .AllowAnyMethod();
                });
        });
        
        return services;
    }

    public static IServiceCollection AddAppDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<AuditInterceptor>();
        services.AddDbContext<AppDbContext>((sp, options) =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");

            var interceptor = sp.GetRequiredService<AuditInterceptor>();

            options.UseSqlServer(connectionString)
                .AddInterceptors(interceptor);
        });
        return services;
    }
}