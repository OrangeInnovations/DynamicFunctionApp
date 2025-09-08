using DynamicFunctionApp.MiddleWares;
using DynamicFunctionApp.Models;
using DynamicFunctionApp.Repositories;
using DynamicFunctionApp.Services;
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

            services.AddScoped<IMetaService, MetaService>();
            services.AddScoped<ICategoryDataService, SqlCategoryDataService>();
            services.AddSingleton<OpenApiGenerator>();
            services.AddScoped<ISqlRepository, SqlRepository>();

            return services;
        }
    }
}
