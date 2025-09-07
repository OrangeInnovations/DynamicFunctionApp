using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.MiddleWares
{
    using Microsoft.Azure.Functions.Worker;
    using Microsoft.Azure.Functions.Worker.Http;
    using Microsoft.Azure.Functions.Worker.Middleware;
    using Microsoft.Extensions.DependencyInjection;
    using System.Net;
    using System.Security.Policy;
    using System.Text;

    public class SwaggerMiddleware : IFunctionsWorkerMiddleware
    {
        public async Task Invoke(FunctionContext context, FunctionExecutionDelegate next)
        {
            var req = await context.GetHttpRequestDataAsync();

            // Serve Swagger JSON at /swagger/v1/swagger.json
            string urlAbsolutePath = req?.Url.AbsolutePath;
            if (string.Equals(urlAbsolutePath,"/api/swagger/v1/swagger.json", StringComparison.OrdinalIgnoreCase))
            {
                var generator = context.InstanceServices.GetRequiredService<OpenApiGenerator>();
                var swaggerJson = await generator.GenerateSwagger();

                var response = req.CreateResponse(HttpStatusCode.OK);
                response.Headers.Add("Content-Type", "application/json");
                await response.WriteStringAsync(swaggerJson, Encoding.UTF8);
                return;
            }

            await next(context);
        }
    }

}
