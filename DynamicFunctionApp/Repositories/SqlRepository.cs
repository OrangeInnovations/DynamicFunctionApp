using DynamicFunctionApp.Models;
using Microsoft.Extensions.Logging;
using System;
using Microsoft.Data.SqlClient;
using System.Dynamic;

namespace DynamicFunctionApp.Repositories
{
    public class SqlRepository : ISqlRepository
    {
        private readonly ILogger<SqlRepository> logger;

        public SqlRepository(ILogger<SqlRepository> logger)
        {
            this.logger = logger;
        }

        public async Task<List<ExpandoObject>> RunSqlQueryWithResult(MetaData metaData, string sql, IDictionary<string, object> parameters)
        {
            var results = new List<ExpandoObject>();

            IDictionary<string, object> keyValuePairs = new ExpandoObject();
            keyValuePairs["name"] = "test name";
            keyValuePairs["dept"] = parameters.FirstOrDefault().Value;
            keyValuePairs["sqlQuery"] = sql;
            results.Add((ExpandoObject)keyValuePairs);

            return results;

            //followings are normal code template
            //string connectionString = "";//find it use meta data
            //using (SqlConnection conn = new SqlConnection(connectionString))
            //using (SqlCommand cmd = new SqlCommand(sql, conn))
            //{
            //    conn.Open();
            //    AddCmdParameters(cmd.Parameters, parameters);
            //    using (SqlDataReader reader = cmd.ExecuteReader())
            //    {
            //        while (reader.Read())
            //        {
            //            IDictionary<string, object> row = new ExpandoObject();

            //            for (int i = 0; i < reader.FieldCount; i++)
            //            {
            //                row[reader.GetName(i)] = reader.IsDBNull(i) ? null : reader.GetValue(i);
            //            }
            //            results.Add((ExpandoObject)row);
            //        }
            //    }
            //}

            //return results;
        }

        private void AddCmdParameters(SqlParameterCollection collection, IDictionary<string, object> parameters)
        {
            foreach (var param in parameters)
            {
                // Handles nulls correctly
                collection.AddWithValue(param.Key, param.Value ?? DBNull.Value);
            }
           
        }
    }

}
