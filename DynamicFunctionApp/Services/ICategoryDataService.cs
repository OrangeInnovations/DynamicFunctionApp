using Microsoft.AspNetCore.Http;

namespace DynamicFunctionApp.Services
{
    public interface ICategoryDataService
    {
        string Category {  get; }
        dynamic QueryDataService(HttpRequest req);
    }
}
