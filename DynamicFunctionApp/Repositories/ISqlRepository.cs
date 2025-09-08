using DynamicFunctionApp.Models;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Repositories
{
    public interface ISqlRepository
    {
        Task<List<ExpandoObject>> RunSqlQueryWithResult(MetaData metaData, string sql, IDictionary<string, object> parameters);
    }

}
