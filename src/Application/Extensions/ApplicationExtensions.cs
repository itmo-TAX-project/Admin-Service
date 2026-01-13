using Application.Services;
using Application.Services.Interfaces;
using Microsoft.Extensions.DependencyInjection;

namespace Application.Extensions;

public static class ApplicationExtensions
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<IBanService, BanService>();
        services.AddScoped<IRefundService, RefundService>();
        services.AddScoped<IAccountDeleteService, AccountDeleteService>();

        return services;
    }
}