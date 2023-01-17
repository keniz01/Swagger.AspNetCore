using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Sidetrade.Foundation.Swagger.Headers
{
    public static class SwaggerHeaderExtensions
    {
        /// <summary>
        /// Adds an HTTP header to the list of Open API operation filter parameters.
        /// </summary>
        /// <typeparam name="T">Type of attribute.</typeparam>
        /// <param name="operation">Open Api operation.</param>
        /// <param name="context">Operation filter context.</param>
        /// <param name="header">Swagger headr properties.</param>
        public static void AddHeaderFilter<T>(this OpenApiOperation operation, OperationFilterContext context, SwaggerHeader header)
        {
            var headerAttributes = context.ApiDescription.ActionDescriptor.FilterDescriptors
                .Select(filterDescriptor => filterDescriptor.Filter)
                .Union(context.MethodInfo.DeclaringType!.GetCustomAttributes(true))
                .Union(context.MethodInfo.GetCustomAttributes(true))
                .OfType<T>()
                .ToList();

            if (headerAttributes.Count == 0)
            {
                return;
            }

            operation.Parameters ??= new List<OpenApiParameter>();

            if (!operation.Parameters.Any(p => p.Name == header.Name))
            {
                operation.Parameters.Add(new OpenApiParameter
                {
                    Name = header.Name,
                    In = ParameterLocation.Header,
                    Description = header.Description,
                    Required = false,
                    Schema = new OpenApiSchema { Type = header.Type }
                });
            }
        }
    }
}
