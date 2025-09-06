using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Models
{
    public class ClientPrincipalData
    {
        public string IdentityProvider { get; set; }
        public string UserId { get; set; }
        public string UserDetails { get; set; }
        public string AuthenticationType { get; set; }
        public List<ClientClaim> Claims { get; set; }
    }

    public class ClientClaim
    {
        public string Typ { get; set; }
        public string Val { get; set; }

        public string Type => Typ;
        public string Value => Val;
    }
}
