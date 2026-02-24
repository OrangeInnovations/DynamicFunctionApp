using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Models
{
    public class MetaData
    {
        public  int Id { get; set; }
        public required string EndPoint { get; set; }
        public string Verb { get; set; } 
        public required string DataCategory { get; set; }
        public string? ConnectionId { get; set; }
        //cosmos use
        public string? ContainerName { get; set; }

        public string? Query { get; set; }
        public string? QueryType { get; set; }
        public List<ParamterMeta> ParamterMetaList { get; set; }
    }

    public class ParamterMeta
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string TypeName { get; set; }
        public int MetaId { get; set; }
        public MetaData MetaData { get; set; }
    }
}
