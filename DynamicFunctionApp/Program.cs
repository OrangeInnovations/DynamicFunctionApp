using DynamicFunctionApp;
using DynamicFunctionApp.DemoData;
using DynamicFunctionApp.Infrastructure;
using DynamicFunctionApp.MiddleWares;
using DynamicFunctionApp.Models;
using Google.Protobuf.WellKnownTypes;
using Microsoft.ApplicationInsights.Extensibility;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;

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
        builder.UseMiddleware<SwaggerMiddleware>();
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
        services.Register(context.Configuration);

        //services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
        //                    .AddJwtBearer(options =>
        //                    {
        //                        options.Authority = "https://login.microsoftonline.com/{tenantId}/v2.0";
        //                        options.Audience = "api://your-client-id";
        //                    });

        //services.AddAuthorization();
    })
    .Build();

using (var scope = host.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<MetaDbContext>();
    //dbContext.Database.Migrate(); // Apply migrations
    var metaSeeder = scope.ServiceProvider.GetRequiredService<MetaSeeder>();

    metaSeeder.Seed().GetAwaiter().GetResult();

    var demoDbContext = scope.ServiceProvider.GetRequiredService<DemoDbContext>();

    var demoSeeder = scope.ServiceProvider.GetRequiredService<DemoSeeder>();

    demoSeeder.Seed().GetAwaiter().GetResult();
}

host.Run();