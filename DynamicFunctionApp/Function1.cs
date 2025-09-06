//using DynamicFunctionApp.Models;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Azure.Functions.Worker;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Options;

//namespace DynamicFunctionApp;

//public class Function1
//{
//    private readonly ILogger<Function1> _logger;
//    private readonly MySettings settings;

//    public Function1(ILogger<Function1> logger, IOptions<MySettings> settings)
//    {
//        _logger = logger;
//        this.settings = settings.Value;
//    }

//    [Function("Function1")]
//    public IActionResult Run([HttpTrigger(AuthorizationLevel.Function, "get", "post")] HttpRequest req)
//    {
//        _logger.LogInformation("C# HTTP trigger function processed a request.");
//        return new OkObjectResult($"Welcome to Azure Functions {settings.Greeting}!");
//    }
//}