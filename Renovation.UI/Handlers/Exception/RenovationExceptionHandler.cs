using Microsoft.AspNetCore.Diagnostics;

namespace Renovation.UI.Handlers.Exception
{
    public class RenovationExceptionHandler : IExceptionHandler
    {
        //use a custom logger here. 
        private readonly ILogger<RenovationExceptionHandler> _logger;
        public RenovationExceptionHandler(ILogger<RenovationExceptionHandler> logger)
        {
            _logger = logger;
        }

        public ValueTask<bool> TryHandleAsync(HttpContext httpContext, System.Exception exception, CancellationToken cancellationToken)
        {
            //any exceptions take place just add here.
            var statusCode = exception switch
            {
                ArgumentNullException => 400,
                ArgumentException => 400,
                HttpRequestException => 500,
                InvalidOperationException => 400,
                UnauthorizedAccessException => 401,
                KeyNotFoundException => 404,
                _ => 500
            };

            _logger.LogError(exception.Message, "An error occurred while processing the renovation request.");
            httpContext.Response.StatusCode = statusCode;
            return ValueTask.FromResult(false);
        }
    }
}
