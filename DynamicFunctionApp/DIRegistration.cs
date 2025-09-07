using DynamicFunctionApp.MiddleWares;
using DynamicFunctionApp.Services;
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
        public static IServiceCollection Register(this IServiceCollection services)
        {
            services.AddScoped<IMetaService, MetaService>();
            services.AddScoped<ICategoryDataService, SqlCategoryDataService>();
            services.AddSingleton<OpenApiGenerator>();

            return services;
        }
    }
}
