using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Tiimely.Api.Features.Threads;

namespace Tiimely.Api.Composition;

public static class RegisterServices
{
    public static IServiceCollection AddApiServices(
        this IServiceCollection services, IConfiguration config)
    {
        services.AddEndpointsApiExplorer();
        services.AddOpenApi();

        // The runner that processes the threads
        services.AddScoped<IRunner, Runner>();

        // A CSV provider that is hardcoded to read from Data/threads.csv
        services.AddSingleton<ICsvProvider>(_ =>
            new FileCsvProvider(Path.Combine(AppContext.BaseDirectory, "Data", "threads.csv")));

        return services;
    }
}
