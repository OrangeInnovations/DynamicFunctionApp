using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Models
{
    public class Constants
    {
        public static Dictionary<string, Type> TypeMap = new Dictionary<string, Type>
        {
            { "int", typeof(int) },
            { "string", typeof(string) },
            { "datetime", typeof(DateTime) }
        };
    }
}
