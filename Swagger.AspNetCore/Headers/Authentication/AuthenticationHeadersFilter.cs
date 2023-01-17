using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Sidetrade.Foundation.Swagger.Headers.AllHeaders
{
    public class AuthenticationHeadersFilter : IOperationFilter
    {
        /// <summary>
        /// Swagger: Creates new required http header.
        /// </summary>
        /// <param name="operation"> Open Api Operation.</param>
        /// <param name="context">Operation Filter Context.</param>
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var globalAttributes = context.ApiDescription.ActionDescriptor.FilterDescriptors.Select(p => p.Filter);
            var controllerAttributes = context.MethodInfo?.DeclaringType?.GetCustomAttributes(true);
            var methodAttributes = context.MethodInfo?.GetCustomAttributes(true);
            var produceAttributes = globalAttributes
                .Union(controllerAttributes ?? throw new InvalidOperationException())
                .Union(methodAttributes!)
                .OfType<AddAuthenticationHeadersAttribute>()
                .ToList();

            if (produceAttributes.Count == 0)
            {
                return;
            }

            if (operation.Parameters == null)
            {
                operation.Parameters = new List<OpenApiParameter>();
            }

            AddHeaderParameter("X-CORRELATION-ID", operation.Parameters);
            AddHeaderParameter("Authorization", operation.Parameters);
            AddHeaderParameter("X-MEMBER-ID", operation.Parameters);
            AddHeaderParameter("X-USER-ID", operation.Parameters);
            AddHeaderParameter("X-METAMEMBER-ID", operation.Parameters);
            AddHeaderParameter("X-CULTURE", operation.Parameters);
            AddHeaderParameter("X-UTCOFFSET", operation.Parameters);
        }

        private static void AddHeaderParameter(string headerName, IList<OpenApiParameter> parameters, bool isRequired = false)
        {
            if (!parameters.Any(p => p.Name == headerName))
            {
                parameters.Add(new OpenApiParameter
                {
                    Name = headerName,
                    In = ParameterLocation.Header,
                    Required = isRequired
                });
            }
        }
    }
}
