using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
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
    }
}
