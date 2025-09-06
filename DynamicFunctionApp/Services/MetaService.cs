using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Services
{
    public class MetaService: IMetaService
    {
        public string GetCategoryByPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return string.Empty;
            }

            //use path as key to search database or other data source
            if (path.ToLower().StartsWith("employees"))
            {
                return "sql";
            }

            return string.Empty;
        }
    }
}
