using Microsoft.AspNetCore.Mvc;
using Tiimely.Api.Features.Threads.Dtos;

namespace Tiimely.Api.Features.Threads;

public static class Endpoints
{
    public static IEndpointRouteBuilder MapThreadEndpoints(this IEndpointRouteBuilder group)
    {
        RouteGroupBuilder threadsRoute = group.MapGroup("/threads").WithTags("Threads");

        // GET that reads the harcoded CSV and returns each event mapped to
        //the spec required DTO
        threadsRoute.MapGet("/hardcoded", async ([FromServices] ICsvProvider csv,
                                    [FromServices] IRunner runner,
                                    CancellationToken ct) =>
        {
            await using Stream stream = await csv.OpenAsync(ct);
            RunSpec spec = CsvParser.Parse(stream);

            var events = new List<ThreadEvent>();
            ThreadResult result = await runner.RunAsync(spec, new Progress<ThreadEvent>(threadEvent => events.Add(threadEvent)), ct);

            return Results.Ok(ThreadEventMapper.ToSpecLines(events, result.TotalSeconds));
        })
        .WithName("HardcodedThreads")
        .Produces<ThreadEventsDto>(StatusCodes.Status200OK)
        .WithOpenApi();

        return group;
    }
}
