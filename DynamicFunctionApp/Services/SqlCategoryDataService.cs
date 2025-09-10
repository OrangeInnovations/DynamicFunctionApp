using DynamicFunctionApp.Extentions;
using DynamicFunctionApp.Models;
using DynamicFunctionApp.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Dynamic;
using System.Text.Json;
using JsonSerializer = System.Text.Json.JsonSerializer;

namespace DynamicFunctionApp.Services
{
    public class SqlCategoryDataService : ICategoryDataService
    {
        private readonly ILogger<SqlCategoryDataService> logger;
        private readonly ISqlRepository sqlRepository;

        public SqlCategoryDataService(ILogger<SqlCategoryDataService> logger, ISqlRepository sqlRepository)
        {
            this.logger = logger;
            this.sqlRepository = sqlRepository;
        }

        public string Category => "Sql";

       

        public async Task<dynamic> QueryDataService(HttpRequest req, MetaData metaData)
        {
            (string sql, IDictionary<string, object> parameters) data = await GetParameters(req, metaData);
            logger.LogInformation($"sql = {data.sql}");

            List<ExpandoObject> results = await sqlRepository.RunSqlQueryWithResult(metaData, metaData.Query, data.parameters);
            
            if (!results.Any())
            {
                return "";
            }
            else if (results.Count == 1)
            {
                var result = results.First();
                return result;
            }
            else 
            {
                return results;
            }
        }

        async Task<(string sql, IDictionary<string, object> parameters)>  GetParameters(HttpRequest req, MetaData metaData)
        {
            string sql = string.Empty;
            IDictionary<string, object> parameters = new Dictionary<string, object>();

            sql = metaData.Query;// req.Query["sqlQuery"];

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
