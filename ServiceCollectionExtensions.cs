using BasicMath.Core.Abstractions;
using BasicMath.Core.Engine;
using BasicMath.Core.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BasicMath.Core.DependencyInjection;

public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Registers the engine and the service. Both are stateless, so singleton is safe.
    /// </summary>
    public static IServiceCollection AddBasicMath(this IServiceCollection services)
    {
        services.AddSingleton<IBasicMathEngine, BasicMathEngine>();
        services.AddSingleton<IBasicMathService, BasicMathService>();
        return services;
    }
}
