using AutoMapper;
using Microsoft.EntityFrameworkCore;
using System.Net;
using System.Text.Json;

namespace tienda.Api.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _request;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _request = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _request(context);
            }
            catch (Exception ex)
            {
                await ManejarExceptionAsync(context, ex);
            }
        }

        private Task ManejarExceptionAsync(HttpContext context, Exception exception)
        {
            HttpStatusCode statusCode;
            string mensaje;

            switch (exception)
            {
                case ArgumentNullException:
                case ArgumentException:
                    statusCode = HttpStatusCode.BadRequest;
                    mensaje = exception.Message;
                    break;

                case InvalidOperationException:
                    statusCode = HttpStatusCode.BadRequest;
                    mensaje = exception.Message;
                    break;

                case UnauthorizedAccessException:
                    statusCode = HttpStatusCode.Unauthorized;
                    mensaje = exception.Message;
                    break;

                case KeyNotFoundException:
                    statusCode = HttpStatusCode.NotFound;
                    mensaje = exception.Message;
                    break;

                case DbUpdateException dbEx:
                    statusCode = HttpStatusCode.BadRequest;
                    mensaje = dbEx.InnerException != null
                        ? dbEx.InnerException.Message
                        : dbEx.Message;
                    break;

                case AutoMapperMappingException mapEx:
                    statusCode = HttpStatusCode.InternalServerError;
                    mensaje = $"Error de mapeo: {mapEx.Message}";
                    break;

                default:
                    statusCode = HttpStatusCode.InternalServerError;
                    mensaje = $"Error interno del servidor: {exception.Message}";
                    break;
            }

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var respuesta = JsonSerializer.Serialize(new
            {
                status = (int)statusCode,
                type = exception.GetType().Name,
                detail = mensaje
            });

            return context.Response.WriteAsync(respuesta);
        }
    }
}