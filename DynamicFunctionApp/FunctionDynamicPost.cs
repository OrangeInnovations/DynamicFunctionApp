using DynamicFunctionApp.Extentions;
using DynamicFunctionApp.Models;
using DynamicFunctionApp.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Extensions.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace DynamicFunctionApp;

public class FunctionDynamicPost
{
    private readonly ILogger<FunctionDynamicGet> _logger;
    private readonly IEnumerable<ICategoryDataService> _dataservices;
    private readonly IMetaService _metaService;

    public FunctionDynamicPost(ILogger<FunctionDynamicGet> logger, IEnumerable<ICategoryDataService> dataServices, IMetaService metaService)
    {
        _logger = logger;
        _dataservices = dataServices;
        _metaService = metaService;
    }

    [Function("DynamicPost")]
    public async Task<IActionResult> DynamicPost(
    [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "{*path}")] HttpRequest req, string path)
    {
        _logger.LogInformation($"Route: {path}");

        //await LoggingRequest(req);

        string lowerPath = path.ToLower();

        MetaData metaData = _metaService.GetMetaDataByPath(lowerPath, "post");
        if (metaData == null)
        {
            return new NotFoundResult();
        }

        ICategoryDataService dataService = FindDataService(metaData.DataCategory);
        if (dataService == null)
        {
            return new NotFoundResult();
        }

        dynamic result = await dataService.QueryDataService(req, metaData);
        if (result == null)
        {
            return new NotFoundResult();
        }
        
        return new OkObjectResult(result);
    }

    private async Task LoggingRequest(HttpRequest req)
    {
        string queryString = req.QueryString.ToString();
        var headers = req.Headers.ToDictionary(h => h.Key, h => h.Value.ToString());
        var body = await req.ReadRequestBodyAsString();
        _logger.LogInformation($"QueryString: {queryString}");
        _logger.LogInformation($"Headers: {headers}");
        _logger.LogInformation($"Body: {body}");
    }

    private ICategoryDataService FindDataService(string category)
    {
        var dataService = _dataservices.FirstOrDefault(c => string.Equals(c.Category, category, StringComparison.OrdinalIgnoreCase));

        return dataService;
    }




}