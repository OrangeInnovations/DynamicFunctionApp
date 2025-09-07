namespace DynamicFunctionApp.MiddleWares
{
    using Microsoft.OpenApi;
    using System.IO;
    using System.Text;

    public class OpenApiGenerator
    {
        public async Task<string> GenerateSwagger()
        {
            var doc = new OpenApiDocument
            {
                Info = new OpenApiInfo
                {
                    Title = "My Isolated Function API",
                    Version = "v1"
                },
                Paths = new OpenApiPaths
                {
                    ["/api/{*path}"] = new OpenApiPathItem
                    {
                        Operations  = new ()
                        {
                            [HttpMethod.Get] = new OpenApiOperation
                            {
                                Description = "Returns all get messages",
                                Responses = new OpenApiResponses
                                {
                                    ["200"] = new OpenApiResponse
                                    {
                                        Description = "OK",
                                        Content = new Dictionary<string, OpenApiMediaType>
                                        {
                                             ["application/json"] = new OpenApiMediaType
                                             {
                                                  Schema = new OpenApiSchema
                                                  {
                                                      Type = JsonSchemaType.String
                                                  }
                                             }
                                        }
                                    }
                                }
                            }
                        }
                    }
                    
                }
            };

            //var sb = new StringBuilder();
            //var writer = new OpenApiJsonWriter(new StringWriter(sb));
            //doc.SerializeAsV3(writer);
            //writer.Flush();
            //return sb.ToString();

            var outputString = await doc.SerializeAsJsonAsync(OpenApiSpecVersion.OpenApi2_0);

            return outputString;
        }
    }

}