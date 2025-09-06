using DynamicFunctionApp.Models;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Security.Claims;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DynamicFunctionApp.Extentions
{
    public static class HttpRequestExtention
    {
        public static async Task<string> ReadRequestBodyAsString(this HttpRequest request)
        {
            // Enable buffering to allow reading the body multiple times
            request.EnableBuffering();

            // Read the body as string
            using var reader = new StreamReader(
                request.Body,
                encoding: Encoding.UTF8,
                detectEncodingFromByteOrderMarks: false,
                bufferSize: 1024,
                leaveOpen: true);

            string body = await reader.ReadToEndAsync();

            // Reset the stream position for the next middleware
            request.Body.Position = 0;

            return body;
        }
        
        public static ClaimsPrincipal? GetClientPrincipal(this HttpRequest req)
        {
            if (!req.Headers.TryGetValue("X-MS-CLIENT-PRINCIPAL", out var header))
                return null;

            var encoded = header.First();
            var decoded = Encoding.UTF8.GetString(Convert.FromBase64String(encoded));
            var principalData = JsonSerializer.Deserialize<ClientPrincipalData>(decoded);

            var claims = principalData?.Claims?
                .Select(c => new Claim(c.Type, c.Value)) ?? Enumerable.Empty<Claim>();

            return new ClaimsPrincipal(new ClaimsIdentity(claims, principalData?.AuthenticationType));
        }
    }
}
