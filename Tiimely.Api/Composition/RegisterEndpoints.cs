using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Tiimely.Api.Features.Threads;

namespace Tiimely.Api.Composition;

public static class EndpointRegistration
{
    public static IApplicationBuilder UseApi(this IApplicationBuilder appBuilder)
    {
        var app = (WebApplication)appBuilder;

        app.MapOpenApi();
        app.UseSwaggerUI(c =>
        {
            c.SwaggerEndpoint("/openapi/v1.json", "Tiimely Threading Task API");
            c.RoutePrefix = "docs"; // I like to make the swagger availble at /docs
        });

        var api = app.MapGroup("/api").WithOpenApi();
        api.MapGet("/health", () => Results.Ok(new { status = "ok" })).WithOpenApi();

        api.MapThreadEndpoints();

        return app;
    }
}
