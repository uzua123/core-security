using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using TsSecurity.Application.Configuration;
using TsSecurity.Application.Interfaces.Services.Core;
using TsSecurity.Application.Interfaces.Services.Data;
using TsSecurity.Application.Mapping;
using TsSecurity.Application.Services.Core;
using TsSecurity.Application.Services.Data;

namespace TsSecurity.Application.IoC
{
    public static class ApplicationServiceRegistration
    {

        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddMappers();
            services.AddValidators();
            //services.AddDataProtection();


            services.AddOptions(configuration);
            services.AddServices();
            return services;
        }

        public static IServiceCollection AddMappers(this IServiceCollection services)
        {
            //services.AddMapster();
            MapsterConfig.RegisterMappings();

            return services;
        }

        public static IServiceCollection AddValidators(this IServiceCollection services)
        {
            services.AddFluentValidationAutoValidation(opt =>
            {
                opt.DisableDataAnnotationsValidation = true;
            });

            services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
            return services;
        }

        public static IServiceCollection AddOptions(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<SecuritySetting>(option =>
            {
                configuration.GetSection("SecuritySetting").Bind(option);
            });
            services.Configure<EmailSetting>(option =>
            {
                configuration.GetSection("EmailSetting").Bind(option);
            });

            return services;
        }

        public static IServiceCollection AddServices(this IServiceCollection services)
        {
            services.AddHttpContextAccessor(); // Para IHttpContextAccessor
            services.AddScoped<IParametroService, ParametroService>();
            services.AddScoped<IEmpresaService, EmpresaService>();
            services.AddScoped<IAplicacionService, AplicacionService>();
            services.AddScoped<IRecursoService, RecursoService>();
            services.AddScoped<IAccionService, AccionService>();
            services.AddScoped<IRolService, RolService>();
            services.AddScoped<IPermisoService, PermisoService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IRestriccionAccesoService, RestriccionAccesoService>();
            services.AddScoped<IUsuarioRolService, UsuarioRolService>();
            services.AddScoped<IDashboardService, DashboardService>();
            services.AddScoped<ISecurityService, SecurityService>(); 
            services.AddScoped<IImportacionService, ImportacionService>();
            services.AddScoped<IExportacionService, ExportacionService>();

            services.AddScoped<IJwtService, JwtService>();
            services.AddScoped<IGeneratorService, GeneratorService>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<ITemplateService, TemplateService>();
            services.AddScoped<IHtmlTemplateService, HtmlTemplateService>();
            services.AddScoped<IExcelService, ExcelService>();

            
            services.AddScoped<IRequestContextService, RequestContextService>();
            services.AddScoped<IUsuarioContextService, UsuarioContextService>();

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IAccesoService, AccesoService>();
            services.AddScoped<IUsuarioMfaService, UsuarioMfaService>();


            return services;
        }
    }
}