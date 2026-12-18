using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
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
    /// <summary>
    /// Dependency injection extensions for registering <see cref="IScriptTaskExecutor"/> services.
    /// </summary>
    public static class ServiceCollectionExtensions
    {
        /// <summary>
        /// Adds the ScriptTaskExecutor to the service collection.
        /// </summary>
        /// <param name="services">The service collection</param>
        /// <param name="librariesPath">Path to JavaScript libraries</param>
        /// <returns>The service collection for chaining</returns>
        /// <remarks>
        /// <para>
        /// IMPORTANT: CALLER App MUST configure logging first.
        /// Required for: Console Apps, WPF, WinForms, Workers, Services, etc.
        /// </para>
        /// <example>
        /// <code>
        /// // For Console Applications:
        /// services.AddLogging(builder => builder.AddConsole());
        /// services.AddScriptTaskExecutor("path/to/libs");
        /// 
        /// // For ASP.NET Core Applications (logging is already configured):
        /// services.AddScriptTaskExecutor("path/to/libs");
        /// </code>
        /// </example>
        /// </remarks>
        public static IServiceCollection AddScriptTaskExecutor(
            this IServiceCollection services,
            string librariesPath)
        {

            // Check if logging is configured and provide helpful error message
            var hasLoggerFactory = services.Any(s => s.ServiceType == typeof(ILoggerFactory));
            var hasLogger = services.Any(s => s.ServiceType == typeof(ILogger<>));

            if (!hasLoggerFactory && !hasLogger)
            {
                throw new InvalidOperationException(
                    "Logging services are not configured. " +
                    "This is required for AddScriptTaskExecutor in: Console Apps, WPF, WinForms, Worker Services, Windows Services, Xamarin/MAUI, etc. " +
                    "Add: services.AddLogging(builder => builder.AddConsole());");
            }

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

