using System.Net;
using System.Text.Json;

namespace Student_Management_System.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;

        public ExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task Invoke(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                context.Response.ContentType = "application/json";

                // Map exception to proper status code
                if (ex is KeyNotFoundException)
                    context.Response.StatusCode = (int)HttpStatusCode.NotFound;
                else
                    context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

                var result = JsonSerializer.Serialize(new
                {
                    statusCode = context.Response.StatusCode,
                    message = ex.Message
                });

                await context.Response.WriteAsync(result);
            }
        }
    }
}