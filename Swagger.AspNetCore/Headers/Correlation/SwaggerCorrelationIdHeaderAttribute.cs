namespace Sidetrade.Foundation.Swagger.Headers.Correlation
{
    /// <summary>
    /// Enforces additional of X-CULTURE property.
    /// </summary>
    [AttributeUsage(AttributeTargets.Method | AttributeTargets.Class)]
    public class SwaggerCorrelationIdHeaderAttribute : Attribute
    {

    }
}
