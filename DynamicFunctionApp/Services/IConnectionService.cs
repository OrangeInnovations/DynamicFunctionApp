using DynamicFunctionApp.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Services
{
    public interface IConnectionService
    {
        Task<string> GetConnection(MetaData metaData);
    }
}
