using Microsoft.Extensions.DependencyInjection;
using ScriptTaskExecutor.Engine.Executors;
using ScriptTaskExecutor.Engine.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ScriptTaskExecutor.Engine
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddScriptTaskExecutor(
            this IServiceCollection services,
            string librariesPath)
        {
            var settings = new ScriptTaskSettings
            {
                LibrariesPath = librariesPath,
            };

            services.AddSingleton(settings);
            services.AddScoped<IScriptTaskExecutor, JsScriptTaskExecutor>();

            return services;
        }
    }
}

