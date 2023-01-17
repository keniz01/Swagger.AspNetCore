using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.Extensions.Options;
using Swashbuckle.AspNetCore.SwaggerUI;

namespace Sidetrade.Foundation.Swagger.Middleware
{
    public class ConfigureSwaggerUIOptions : IConfigureOptions<SwaggerUIOptions>
    {
        private readonly IApiVersionDescriptionProvider _provider;

        public ConfigureSwaggerUIOptions(IApiVersionDescriptionProvider provider) =>
            _provider = provider ?? throw new ArgumentNullException(nameof(provider));

        public void Configure(SwaggerUIOptions options)
        {
            // add a swagger document for each discovered API version
            // note: you might choose to skip or document deprecated API versions differently
            foreach (var description in _provider.ApiVersionDescriptions)
            {
                options.DisplayOperationId();
                options.DisplayRequestDuration();
                options.SwaggerEndpoint($"swagger/{description.GroupName}/swagger.json", $"{description?.GroupName}");

                options.RoutePrefix = string.Empty;
                string swaggerScript = @"(req) => { var newReq = new URL(req.url); 
                    var thisPath = window.location.pathname.split('/');
                    var reqPath = newReq.pathname.split('/');
                    if(thisPath.length > 2 && thisPath[1] != reqPath[1]){
                        newReq.pathname = thisPath[1] + newReq.pathname;
                        req.url = newReq.href;
                    }
                    console.log(newReq);
                    console.log(req);
                    return req; }";

                options.UseRequestInterceptor(swaggerScript.Replace("\n", "").Replace("\r", ""));
            }

        }        
    }
}
