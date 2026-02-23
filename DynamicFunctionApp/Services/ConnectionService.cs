using Azure.Security.KeyVault.Secrets;
using DynamicFunctionApp.Models;

namespace DynamicFunctionApp.Services
{
    public class ConnectionService : IConnectionService
    {
        private readonly SecretClient secretClient;

        public ConnectionService(SecretClient secretClient)
        {
            this.secretClient = secretClient;
        }

        public async Task<string> GetConnection(MetaData metaData)
        {
            string secretName = metaData.ConnectionId;
            Azure.Response<KeyVaultSecret> secret = await secretClient.GetSecretAsync(secretName);
            return secret.Value.Value;
        }
    }
}
