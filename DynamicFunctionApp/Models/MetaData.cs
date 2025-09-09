using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Models
{
    public class MetaData
    {
        public required int Id { get; set; }
        public required string EndPoint { get; set; }
        public required string DataCategory { get; set; }
        public string? ConnectionId { get; set; }
        //cosmos use
        public string? ContainerName { get; set; }

        public string? Query { get; set; }
        public Dictionary<string, string>? ParameterNameType { get; set; }
    }
}
