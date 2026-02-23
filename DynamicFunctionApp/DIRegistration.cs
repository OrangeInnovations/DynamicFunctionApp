using Azure.Identity;
using Azure.Security.KeyVault.Secrets;
using DynamicFunctionApp.DemoData;
using DynamicFunctionApp.Infrastructure;
using DynamicFunctionApp.MiddleWares;
using DynamicFunctionApp.Models;
using DynamicFunctionApp.Repositories;
using DynamicFunctionApp.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DynamicFunctionApp
{
    public static class DIRegistration
    {
        public static IServiceCollection Register(this IServiceCollection services, IConfiguration configuration)
        {
            services.Configure<MySettings>(configuration.GetSection("MySettings"));
            services.AddDbContext<MetaDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("MetaDBConnection")));

            services.AddScoped<MetaSeeder>();

            services.AddScoped<IMetaService, MetaService>();
            services.AddScoped<ICategoryDataService, SqlCategoryDataService>();
            services.AddSingleton<OpenApiGenerator>();
            services.AddScoped<ISqlRepository, SqlRepository>();

            //demo data
            services.AddDbContext<DemoDbContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("DemoDBConnection")));

            services.AddScoped<DemoSeeder>();

            services.AddSingleton(x=> {

                var vaultUrl = new Uri(System.Environment.GetEnvironmentVariable("KeyVaultUrl").ToString()); 
                return new SecretClient(vaultUrl, new DefaultAzureCredential());
            });

            services.AddSingleton<IConnectionService, ConnectionService>();


            return services;
        }
    }
}
