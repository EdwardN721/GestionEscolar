using Microsoft.EntityFrameworkCore;
using System.Text.Json.Serialization;
using GestionEscolar.API.Middleware;
using GestionEscolar.Model.Interfaces;
using GestionEscolar.Business.Services;
using GestionEscolar.Business.Interfaces;
using GestionEscolar.Infrastructure.Data;
using GestionEscolar.Infrastructure.Services;
using GestionEscolar.Model.Interfaces.Services;
using GestionEscolar.Infrastructure.Repositories;
using Serilog;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend",
        policy =>
        {
            policy.WithOrigins("http://localhost:4200") // Puerto por defecto de Next.js
                .AllowAnyHeader()
                .AllowAnyMethod();
        });
});

Log.Logger = new LoggerConfiguration()
    .ReadFrom.Configuration(builder.Configuration)
    .Enrich.FromLogContext()
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day)
    .CreateLogger();

builder.Host.UseSerilog();

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(connectionString));
    
builder.Services.AddScoped<IBlobStorageService, AzureBlobStorageService>();
builder.Services.AddSingleton<IServiceBusService, AzureServiceBusService>();

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
builder.Services.AddScoped<ICatalogoService, CatalogoServicioService>();
builder.Services.AddScoped<IAlumnosService, AlumnoService>();
builder.Services.AddScoped<ISolicitudService, SolicitudService>();
builder.Services.AddScoped<IDocumentoService, DocumentoService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter());
    }); 

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}
app.UseCors("AllowFrontend");
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();