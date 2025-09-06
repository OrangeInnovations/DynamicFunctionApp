//using DynamicFunctionApp.Extentions;
//using DynamicFunctionApp.Services;
//using Microsoft.AspNetCore.Http;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Azure.Functions.Worker;
//using Microsoft.Extensions.Logging;
//using Newtonsoft.Json;
//using static System.Runtime.InteropServices.JavaScript.JSType;

//namespace DynamicFunctionApp;

//public class FunctionDynamicGet
//{
//    private readonly ILogger<FunctionDynamicGet> _logger;
//    private readonly IEnumerable<ICategoryDataService> _dataservices;
//    private readonly IMetaService _metaService;

//    public FunctionDynamicGet(ILogger<FunctionDynamicGet> logger, IEnumerable<ICategoryDataService> dataServices, IMetaService metaService)
//    {
//        _logger = logger;
//        _dataservices = dataServices;
//        _metaService = metaService;
//    }

//    [Function("DynamicGet")]
//    public async Task<IActionResult> DynamicGet(
//    [HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "{*path}")] HttpRequest req,
//    string  path, ILogger log)
//    {
//        log.LogInformation($"Route: {path}");
        
//        await LoggingRequest(req, log);

//        string lowerPath= path.ToLower();

//        string category = _metaService.GetCategoryByPath(lowerPath);
//        if (string.IsNullOrWhiteSpace(category)) 
//        {
//            return new NotFoundResult();
//        }

//        ICategoryDataService dataService = FindDataService(category);
//        if(dataService == null)
//        {
//            return new NotFoundResult();
//        }


//        dynamic result = dataService.QueryDataService(req);
//        if (result == null) 
//        { 
//            return new NotFoundResult();
//        }

//        string json = JsonConvert.SerializeObject(result);
//        return new OkObjectResult(json);
//    }

//    private async Task LoggingRequest(HttpRequest req, ILogger log)
//    {
//        string queryString = req.QueryString.ToString();
//        var headers = req.Headers.ToDictionary(h => h.Key, h => h.Value.ToString());
//        var body = await req.ReadRequestBodyAsString();
//        log.LogInformation($"QueryString: {queryString}");
//        log.LogInformation($"Headers: {headers}");
//        log.LogInformation($"Body: {body}");
//    }

//    private ICategoryDataService FindDataService(string category)
//    {
//        var dataService = _dataservices.FirstOrDefault(c => string.Equals(c.Category, category, StringComparison.OrdinalIgnoreCase));

//        return dataService;
//    }

    


//}