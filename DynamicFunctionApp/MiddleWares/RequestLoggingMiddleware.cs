using DynamicFunctionApp.Extentions;
using Microsoft.AspNetCore.Http;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Middleware;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DynamicFunctionApp.MiddleWares
{
    public class RequestLoggingMiddleware : IFunctionsWorkerMiddleware
    {
        
        private readonly ILogger<RequestLoggingMiddleware> _logger;

        public RequestLoggingMiddleware( ILogger<RequestLoggingMiddleware> logger)
        {
            _logger = logger;
        }

        public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
        {
            var httpContext = context.GetHttpContext();
            if (httpContext == null)
            {
                await next(context);
                return;
            }

            HttpRequest request = httpContext.Request;// context.Request;

            // Read the request body stream
            string bodyAsText = await request.ReadRequestBodyAsString();  

            var requestInfo = new
            {
                request.Method,
                request.Scheme,
                Host = request.Host.ToString(),
                request.Path,
                QueryString = request.QueryString.ToString(),
                request.Protocol,
                Headers = request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                Cookies = request.Cookies.ToDictionary(c => c.Key, c => c.Value),
                request.ContentType,
                request.ContentLength,
                Body = bodyAsText
            };

            var json = JsonSerializer.Serialize(requestInfo, new JsonSerializerOptions { WriteIndented = true });

            _logger.LogInformation("HTTP Request Info:\n{Request}", json);

            // Call the next middleware
            await next(context);
        }
    }

}
