using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace Sidetrade.Foundation.Swagger.Headers.Correlation
{
    /// <summary>
    /// Allows for the X-CORRELATION-ID HTTP header to be added to the request. 
    /// </summary>
    public class CorrelationIdHeaderFilter : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            operation.AddHeaderFilter<SwaggerCorrelationIdHeaderAttribute>(context, new SwaggerHeader("X-CORRELATION-ID", "Correlation Id.", "string"));
        }
    }
}
