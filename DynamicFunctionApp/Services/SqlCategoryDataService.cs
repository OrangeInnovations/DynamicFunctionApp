using DynamicFunctionApp.Extentions;
using DynamicFunctionApp.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DynamicFunctionApp.Services
{
    public class SqlCategoryDataService : ICategoryDataService
    {
        private readonly ILogger<SqlCategoryDataService> logger;

        public SqlCategoryDataService(ILogger<SqlCategoryDataService> logger)
        {
            this.logger = logger;
        }

        public string Category => "Sql";

       

        public async Task<dynamic> QueryDataService(HttpRequest req, MetaData metaData)
        {
            (string sql, IDictionary<string, object> parameters) data = await GetParameters(req, metaData);
            logger.LogInformation($"sql = {data.sql}");

            dynamic result = new
            {
                name="test name",
                dept = data.parameters.FirstOrDefault().Value
            };
            return result; //$"Hellow Employee from {data.parameters.FirstOrDefault().Value}";
        }

        async Task<(string sql, IDictionary<string, object> parameters)>  GetParameters(HttpRequest req, MetaData metaData)
        {
            string sql = string.Empty;
            IDictionary<string, object> parameters = new Dictionary<string, object>();

            sql = req.Query["sqlQuery"];

            string json = await req.ReadRequestBodyAsString();

            if (!string.IsNullOrWhiteSpace(json))
            {
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = false
                };
                try
                {
                    Dictionary<string, object> result = JsonSerializer.Deserialize<Dictionary<string, object>>(json, options);
                    if (result != null)
                    {
                        parameters = result;
                        if (string.IsNullOrWhiteSpace(sql) && parameters.ContainsKey("sqlQuery"))
                        {
                            sql = parameters["sqlQuery"].ToString() ;
                            parameters.Remove("sqlQuery");
                        }
                    }
                }
                catch (Exception e)
                {

                    throw;
                }
                
            }

            return (sql, parameters);
        }

    }

}
