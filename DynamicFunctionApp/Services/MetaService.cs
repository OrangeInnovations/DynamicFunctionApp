using DynamicFunctionApp.Infrastructure;
using DynamicFunctionApp.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Services
{
    public class MetaService: IMetaService
    {
        private readonly MetaDbContext metaDbContext;

        public MetaService(MetaDbContext metaDbContext)
        {
            this.metaDbContext = metaDbContext;
        }
        public MetaData GetMetaDataByPath(string path)
        {
            if (string.IsNullOrEmpty(path))
            {
                return null;
            }

            var meta = metaDbContext.MetaDataSet.Include(o => o.ParamterMetaList).FirstOrDefault(c=>string.Equals(c.EndPoint,path, StringComparison.OrdinalIgnoreCase));

            return meta;
        }
    }
}
