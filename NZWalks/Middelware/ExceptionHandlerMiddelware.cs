using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Net;

namespace NZWalks.Middelware
{
    public class ExceptionHandlerMiddelware
    {
        private readonly ILogger<ExceptionHandlerMiddelware> logger;
        private readonly RequestDelegate next;

        public ExceptionHandlerMiddelware(ILogger<ExceptionHandlerMiddelware> logger, RequestDelegate next)
        {
            this.logger = logger;
            this.next = next;
        }
        public async Task InvokeAsync(HttpContext httpContext)
        {
            try
            {
                await next(httpContext);
            }
            catch (Exception ex)
            {
                var ErrorId = Guid.NewGuid();
                //Log the error
                logger.LogError(ex, $"{ErrorId}: {ex.Message}");
                //Return A Custome response
                httpContext.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
                httpContext.Response.ContentType = "application/json";
                var error = new
                {
                    Id = ErrorId,
                    ErrorMassage = "Something went wrong we are looking for it"
                };
                await httpContext.Response.WriteAsJsonAsync(error);
            }
        }
    }
}
