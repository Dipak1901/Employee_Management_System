using Employee_Management_System.Middleware;
using Microsoft.AspNetCore.Builder;

namespace Employee_Management_System.Extensions
{
    public static class ApplicationBuilderExtensions
    {
        public static IApplicationBuilder UseCustomExceptionHandler(this IApplicationBuilder app)
        {
            return app.UseMiddleware<ExceptionMiddleware>();
        }
    }
}
