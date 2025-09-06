using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Services
{
    public class SqlCategoryDataService : ICategoryDataService
    {
        public SqlCategoryDataService()
        {
        }

        public string Category => "Sql";

       

        public dynamic QueryDataService(HttpRequest req)
        {
            return "Hellow Employee";
        }

        (string sql, Dictionary<string, object> parameters) GetParameters(HttpRequest req)
        {
            string sql = string.Empty;
            Dictionary<string, object> parameters = new Dictionary<string, object>();
            return (sql, parameters);
        }
    }

}
