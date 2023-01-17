using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using Sidetrade.Foundation.Swagger.Headers.AllHeaders;
using Sidetrade.Foundation.Swagger.Headers.Correlation;
using Swashbuckle.AspNetCore.SwaggerGen;
using System.Reflection;

namespace Sidetrade.Foundation.Swagger.Middleware
{
    public class ConfigureSwaggerOptions : IConfigureOptions<SwaggerGenOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider;

        public ConfigureSwaggerOptions(IApiVersionDescriptionProvider provider) =>
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));

        public void Configure(SwaggerGenOptions options)
        {
            // add a swagger document for each discovered API version
            // note: you might choose to skip or document deprecated API versions differently
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                options.SwaggerDoc(description.GroupName, CreateInfoForApiVersion(description));
            }

            options.OperationFilter<CorrelationIdHeaderFilter>();
            options.OperationFilter<AuthenticationHeadersFilter>();

            options.EnableAnnotations();

            options.DocInclusionPredicate((docName, apiDesc) =>
            {
                if (!docName.StartsWith("v")) return true;

                if (!apiDesc.TryGetMethodInfo(out MethodInfo methodInfo)) return false;

                var versions = methodInfo?.DeclaringType?
                    .GetCustomAttributes(true)
                    .OfType<ApiVersionAttribute>()
                    .SelectMany(attr => attr.Versions);

                if (versions?.Count() == 0) return true;

                return (versions ?? new List<ApiVersion>()).Any(v => $"v{v.MajorVersion}" == docName);
            });

            // Bearer token authentication
            var securityDefinition = new OpenApiSecurityScheme
            {
                Name = "Bearer",
                BearerFormat = "JWT",
                Scheme = "bearer",
                Description = "Specify the authorization token.",
                In = ParameterLocation.Header,
                Type = SecuritySchemeType.Http,
            };
            options.AddSecurityDefinition("Bearer", securityDefinition);

            // Make sure swagger UI requires a Bearer token specified
            var securityScheme = new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Id = "Bearer",
                    Type = ReferenceType.SecurityScheme
                }
            };

            var securityRequirements = new OpenApiSecurityRequirement
            {
                { securityScheme, Array.Empty<string>() },
            };

            options.AddSecurityRequirement(securityRequirements);

        }

        private static OpenApiInfo CreateInfoForApiVersion(ApiVersionDescription description)
        {
            var apiName = $"{Assembly.GetEntryAssembly()?.GetName().Name?.Replace(".", " ")} API";
            var info = new OpenApiInfo()
            {
                Title = apiName,
                Version = description.ApiVersion.ToString(),
            };

            if (description.IsDeprecated)
            {
                info.Description += " This API version has been deprecated.";
            }

            return info;
        }
    }
}
