using DynamicFunctionApp.Models;
using Microsoft.Extensions.Logging;
using System;
using Microsoft.Data.SqlClient;
using System.Dynamic;
using Microsoft.Extensions.Configuration;

namespace DynamicFunctionApp.Repositories
{
    public class SqlRepository : ISqlRepository
    {
        private readonly ILogger<SqlRepository> logger;
        private readonly IConfiguration configuration;

        public SqlRepository(ILogger<SqlRepository> logger, IConfiguration configuration)
        {
            this.logger = logger;
            this.configuration = configuration;
        }

        public async Task<List<ExpandoObject>> RunSqlQueryWithResult(MetaData metaData, string sql, IDictionary<string, object> parameters)
        {
            var results = new List<ExpandoObject>();

            //IDictionary<string, object> keyValuePairs = new ExpandoObject();
            //keyValuePairs["name"] = "test name";
            //keyValuePairs["dept"] = parameters.FirstOrDefault().Value;
            //keyValuePairs["sqlQuery"] = sql;
            //results.Add((ExpandoObject)keyValuePairs);

            //return results;

            //followings are normal code template
            string connectionString = configuration.GetConnectionString("DemoDBConnection");// "";//find it use meta data
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    conn.Open();
                    AddCmdParameters(cmd.Parameters, parameters, metaData);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            IDictionary<string, object> row = new ExpandoObject();

                            for (int i = 0; i < reader.FieldCount; i++)
                            {
                                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
                            }
                            results.Add((ExpandoObject)row);
                        }
                    }
                }
            }
            catch (Exception e)
            {

                throw;
            }
            

            return results;
        }

        private void AddCmdParameters(SqlParameterCollection collection, IDictionary<string, object> parameters, MetaData metaData)
        {
            foreach (var param in parameters)
            {
                if(metaData.ParamterMetaList.Any() && metaData.ParamterMetaList.Any(c=> string.Equals( c.Name,param.Key, StringComparison.OrdinalIgnoreCase)))
                {
                    // Handles nulls correctly
                    collection.AddWithValue(param.Key, param.Value );
                }
                
            }
           
        }
    }

}
