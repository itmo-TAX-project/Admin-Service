using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Presentation.Grpc.Controllers;
using Presentation.Grpc.Interceptors;

namespace Presentation.Extensions;

public static class GrpcPresentationLayerExtensions
{
    public static IServiceCollection AddPresentation(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<ErrorHandlerInterceptor>();
        services.AddGrpc(options => options.Interceptors.Add<ErrorHandlerInterceptor>());
        services.AddScoped<GrpcAdminController>();
        services.AddKafka(configuration);

        return services;
    }
}