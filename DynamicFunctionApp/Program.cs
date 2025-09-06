using DynamicFunctionApp;
using DynamicFunctionApp.MiddleWares;
using DynamicFunctionApp.Models;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

//var builder = FunctionsApplication.CreateBuilder(args);

//builder.ConfigureFunctionsWebApplication();

//builder.Services
//    .AddApplicationInsightsTelemetryWorkerService()
//    .ConfigureFunctionsApplicationInsights();

//builder.Build().Run();

var host = new HostBuilder()
    .ConfigureAppConfiguration(config =>
    {
        //config.SetBasePath(Directory.GetCurrentDirectory());
        config.AddJsonFile("appsettings.json", optional: false, reloadOnChange: true);
        config.AddEnvironmentVariables(); // Azure settings or local.settings.json
    })
    .ConfigureFunctionsWebApplication(builder =>
    {
        builder.UseMiddleware<RequestLoggingMiddleware>();
        builder.UseMiddleware<ExceptionHandlingMiddleware>();
    })
    .ConfigureLogging(logging =>
    {
        logging.ClearProviders();
        logging.AddConsole(); // Optional: log to console for local
        logging.AddApplicationInsights(); // 💡 App Insights logging
        logging.SetMinimumLevel(LogLevel.Information);
    })
    .ConfigureServices((context, services) =>
    {
        services.Configure<MySettings>(context.Configuration.GetSection("MySettings"));
        services.Register();

        //
        //services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        //                    .AddJwtBearer(options =>
        //                    {
        //                        options.Authority = "https://login.microsoftonline.com/{tenantId}/v2.0";
        //                        options.Audience = "api://your-client-id";
        //                    });

        //services.AddAuthorization();
    })
    //.ConfigureWebHostDefaults(webBuilder =>
    //{
    //    webBuilder.ConfigureServices(services =>
    //    {
    //        services.Register();
    //        //services.AddSwaggerDocument();
    //        //services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    //        //            .AddJwtBearer(options =>
    //        //            {
    //        //                options.Authority = "https://login.microsoftonline.com/{tenantId}/v2.0";
    //        //                options.Audience = "api://your-client-id";
    //        //            });

    //        //services.AddAuthorization();
    //    });
    //    webBuilder.Configure(app =>
    //    {
    //        //app.UseStaticFiles(); // Serve swagger.yaml from wwwroot
    //        //app.UseRouting();

    //        //// Optional: Serve Swagger UI pointing to swagger.yaml
    //        //app.UseSwaggerUi(options =>
    //        //{
    //        //    options.DocumentTitle = "";
    //        //});
    //        //app.UseOpenApi(options =>
    //        //{
    //        //    options.Path = "/swagger/v1/swagger.json"; // Optional override
    //        //});

    //    });
    //    webBuilder.UseWebRoot("wwwroot");

    //})
    .Build();

host.Run();