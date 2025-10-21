using CourseService.Domain.Abstraction.Services;
using CourseService.Infrastructure.Services.GrpcServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CourseService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions();

        services.AddScoped<IUserGrpcClient, UserGrpcClient>();
        services.AddScoped<ICourseGrpcClient, CourseGrpcClient>();

        return services;
    }
}
