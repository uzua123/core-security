using System.Net;
using System.Text.Json;
using TsSecurity.Application.Constants;

namespace TsSecurity.Api.Middlewares.Exceptions
{
    /// <summary>
    /// Middleware global para manejo de excepciones no controladas en la API.
    /// Intercepta errores, registra logs y devuelve una respuesta estandarizada.
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;

        /// <summary>
        /// Inicializa una nueva instancia del middleware.
        /// </summary>
        /// <param name="next">Siguiente delegado en el pipeline de middleware.</param>
        /// <param name="logger">Logger para registrar errores no controlados.</param>
        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        /// <summary>
        /// Método invocado por el pipeline de ASP.NET Core para procesar la solicitud.
        /// Intenta ejecutar el pipeline y captura cualquier excepción no controlada.
        /// </summary>
        /// <param name="context">Contexto de la solicitud HTTP.</param>
        /// <returns>Una tarea asíncrona.</returns>
        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Ocurrió un error inesperado durante el procesamiento de la solicitud.");

                await HandleExceptionAsync(context, ex);
            }
        }

        /// <summary>
        /// Genera una respuesta de error estandarizada basada en el tipo de excepción.
        /// </summary>
        /// <param name="context">Contexto de la solicitud HTTP.</param>
        /// <param name="exception">Excepción no controlada.</param>
        /// <returns>Una tarea que escribe la respuesta de error.</returns>
        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            // Determinar código de estado HTTP según el tipo de excepción
            var statusCode = exception switch
            {
                UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized, // 401
                KeyNotFoundException => (int)HttpStatusCode.NotFound,           // 404
                _ => (int)HttpStatusCode.InternalServerError                  // 500
            };

            // Mensaje general basado en constantes
            string mensaje = MessageConstant.MESSAGE_FAILED;

            // Detalles del error
            var errores = new List<string> { exception.Message };
            if (exception.InnerException is not null)
            {
                errores.Add($"InnerException: {exception.InnerException.Message}");
            }

            // Respuesta estandarizada
            var response = new
            {
                isSuccess = false,
                message = mensaje,
                errors = errores
            };

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            return context.Response.WriteAsync(jsonResponse);
        }
    }
}