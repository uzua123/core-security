using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using Serilog;
using System.Text;
using TsSecurity.Api.IoC;
using TsSecurity.Api.Middlewares;
using TsSecurity.Api.Middlewares.Exceptions;
using TsSecurity.Application.Configuration;
using TsSecurity.Application.IoC;
using TsSecurity.Infrastructure.Context;
using TsSecurity.Infrastructure.IoC;

var builder = WebApplication.CreateBuilder(args);
var configuration = builder.Configuration;
// notificaciones.ts.soporte@gmail.com @Dmin123

// CONFIGURACIÓN DE SERILOG
var logger = new LoggerConfiguration()
    .ReadFrom.Configuration(configuration)
    .Enrich.FromLogContext()
    .CreateLogger();

builder.Logging.ClearProviders();
builder.Logging.AddSerilog(logger);

// CORS Policy
builder.Services.Configure<CorsSetting>(configuration.GetSection("CorsOrigin"));
var corsSetting = new CorsSetting();
configuration.GetSection("CorsOrigin").Bind(corsSetting);

builder.Services.AddCors(options =>
{
    options.AddPolicy(name: corsSetting.Name, builder =>
    {
        if (corsSetting.Urls != null && corsSetting.Urls.Any())
        {
            builder.WithOrigins(corsSetting.Urls.ToArray())
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        }
        else
        {
            // Solo si no hay orígenes definidos
            builder.AllowAnyOrigin()
                   .AllowAnyHeader()
                   .AllowAnyMethod();
        }
    });
});

// API Services
builder.Services.AddApiServices();
// Application & Infrastructure DI
builder.Services.AddApplicationServices(configuration);
builder.Services.AddInfrastructureServices(configuration);

// Registro del handler de autorización
builder.Services.AddScoped<IAuthorizationHandler, PermisoHandler>();

// JWT Authentication con AppSettings
var appSecuritySettingSection = configuration.GetSection("SecuritySetting");
builder.Services.Configure<SecuritySetting>(appSecuritySettingSection);
var appSecuritySetting = appSecuritySettingSection.Get<SecuritySetting>();
var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(appSecuritySetting.Jwt.SecretKey));

builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opt =>
    {
        opt.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = key,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
        opt.Events = new JwtBearerEvents
        {
            OnAuthenticationFailed = context =>
            {
                if (context.Exception is SecurityTokenExpiredException)
                {
                    context.Response.Headers.Append("IS-TOKEN-EXPIRED", "true");
                }
                return Task.CompletedTask;
            }
        };
    });

builder.Services.AddEndpointsApiExplorer();

var app = builder.Build();

// CORS Middleware
app.UseCors(corsSetting.Name);

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();

    // Inicializar Base de Datos (DbContextAppInitializer)
    using (var scope = app.Services.CreateScope())
    {
        var initializer = scope.ServiceProvider.GetRequiredService<IDatabaseInitializer>();
        await initializer.InitializeAsync();
    }
}

// Middlewares personalizados
app.UseMiddleware<ExceptionMiddleware>();

app.UseHttpsRedirection();

// Autenticación y Autorización
app.UseAuthentication();
app.UseMiddleware<UsuarioClaimsMiddleware>();
app.UseAuthorization();

// Rutas (Controllers)
app.MapControllers().RequireAuthorization();

app.Run();