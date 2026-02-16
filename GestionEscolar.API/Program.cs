using Serilog;
using GestionEscolar.API.Filters;
using GestionEscolar.API.Middleware;
using Microsoft.EntityFrameworkCore;
using GestionEscolar.API.Extensions;
using System.Text.Json.Serialization;
using GestionEscolar.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

//Cors
builder.Services.AddCorsExtension(builder.Configuration);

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

// DB
builder.Services.AddAppDbContext(builder.Configuration);

// FluentValidation
builder.Services.AddValidationServices();

// Servicios
builder.Services.AddServices();


builder.Services.AddControllers(options =>
{
    options.Filters.Add<AsyncValidationFilter>();
});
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