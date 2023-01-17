using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Sidetrade.Foundation.Swagger.Middleware;

namespace Sidetrade.Foundation.Swagger
{
    public static class SwaggerExtensions
    {
        /// <summary>
        /// Adds Sidetrade Swagger services to middleware.
        /// </summary>
        /// <param name="app">IApplicationBuilder.</param>
        /// <returns>IApplicationBuilder.</returns>
        public static IApplicationBuilder UseSidetradeSwagger(this IApplicationBuilder app)
        {
            
            app.UseSwagger();
            app.UseSwaggerUI();

            app.UseStaticFiles();

            return app;
        }

        /// <summary>
        /// Registers Sidetrade Swagger services.
        /// </summary>
        /// <param name="services">IServiceCollection.</param>
        /// <returns>IServiceCollection.</returns>
        public static IServiceCollection AddSidetradeSwagger(this IServiceCollection services)
        {
            services.AddEndpointsApiExplorer();
            services.AddSwaggerGen();

            services.AddApiVersioning(options =>
            {
                options.DefaultApiVersion = new ApiVersion(1, 0);
                options.AssumeDefaultVersionWhenUnspecified = true;
                options.ReportApiVersions = true;
            });

            services.AddVersionedApiExplorer(options =>
            {
                options.GroupNameFormat = "'v'VVV";
                options.SubstituteApiVersionInUrl = true;
            });

            services.ConfigureOptions<ConfigureSwaggerOptions>();
            services.ConfigureOptions<ConfigureSwaggerUIOptions>();
            return services;
        }
    }
}
