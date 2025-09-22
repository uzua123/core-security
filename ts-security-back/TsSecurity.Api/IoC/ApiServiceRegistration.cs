using Microsoft.AspNetCore.Mvc;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.Filters;
using System.Reflection;
using TsSecurity.Application.Constants;

namespace TsSecurity.Api.IoC
{
    public static class ApiServiceRegistration
    {
        public static IServiceCollection AddApiServices(this IServiceCollection services)
        {
            services.AddControllers(); 
            services.AddApiBehavior();
            services.AddSwaggerService();

            return services;
        }

        public static IServiceCollection AddApiBehavior(this IServiceCollection services)
        {
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = context =>
                {
                    var errores = context.ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .GroupBy(x => x.Key)
                        .Select(g => g.First().Value?.Errors.First().ErrorMessage)
                        .ToList();

                    var response = new
                    {
                        isSuccess = false,
                        message = MessageConstant.MESSAGE_VALIDATION_ERROR,
                        errors = errores
                    };

                    return new BadRequestObjectResult(response);
                };
            });

            return services;
        }

        public static IServiceCollection AddSwaggerService(this IServiceCollection services)
        {
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "TsSecurity API",
                    Version = "v1",
                    Description = "Documentación de la API de seguridad",
                    Contact = new OpenApiContact { Name = "Soporte", Email = "soporte@tsecurity.com" }
                });

                var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
                var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
                if (File.Exists(xmlPath))
                {
                    c.IncludeXmlComments(xmlPath);
                }

                c.ExampleFilters();

                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header usando el esquema Bearer. Ejemplo: 'Bearer {token}'",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.Http,
                    Scheme = "bearer",
                    BearerFormat = "JWT"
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

            services.AddSwaggerExamples();

            // Buscar ejemplos en el mismo ensamblado donde está este código (TsSecurity.Api)
            var assembly = Assembly.GetExecutingAssembly();

            var exampleTypes = assembly.GetTypes()
                .Where(t => t.GetInterfaces()
                    .Any(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IExamplesProvider<>)));

            foreach (var type in exampleTypes)
            {
                var serviceInterface = type.GetInterfaces()
                    .FirstOrDefault(i => i.IsGenericType && i.GetGenericTypeDefinition() == typeof(IExamplesProvider<>));

                if (serviceInterface != null)
                {
                    services.AddSingleton(serviceInterface, Activator.CreateInstance(type)!);
                }
            }

            return services;
        }

    }
}
