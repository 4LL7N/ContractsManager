using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using System.Threading.Tasks;

namespace CRUDExample.Middleware
{
    // You may need to install the Microsoft.AspNetCore.Http.Abstractions package into your project
    public class ExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionHandlingMiddleware> _logger;

        public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
        {
            _next = next;//represents the subsequent middleware in the HTTP request pipeline
            _logger = logger;
        }

        public async Task Invoke(HttpContext httpContext)
        {
            try
            {


                await _next(httpContext);
            }catch(Exception ex){
                if(ex.InnerException is not null)
                {
                    _logger.LogError("ExeptionHandlingMiddlware {ExceptionType} \n {ExceptionMessage}", ex.InnerException.GetType().ToString(),ex.InnerException.Message);
                }
                else
                {
                    _logger.LogError("ExeptionHandlingMiddlware {ExceptionType} \n {ExceptionMessage}", ex.GetType().ToString(), ex.Message);
                }
                //not generating custom error response for now, rethrowing the exception so that it can be handled by other middlewares or the default exception handler
                //httpContext.Response.StatusCode = 500; // Internal Server Error
                //await httpContext.Response.WriteAsync("Error occured while processing your request. Please try again later.");
                throw;
            }
        }
    }

    // Extension method used to add the middleware to the HTTP request pipeline.
    public static class ExceptionHandlingMiddlewareExtensions
    {
        public static IApplicationBuilder UseExceptionHandlingMiddleware(this IApplicationBuilder builder)
        {
            return builder.UseMiddleware<ExceptionHandlingMiddleware>();
        }
    }
}
