using DynamicFunctionApp.Models;
using Microsoft.AspNetCore.Http;

namespace DynamicFunctionApp.Services
{
    public interface ICategoryDataService
    {
        string Category {  get; }
        Task<dynamic> QueryDataService(HttpRequest req,MetaData metaData);
    }
}
