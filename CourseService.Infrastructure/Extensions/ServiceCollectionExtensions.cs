using CourseService.Domain.Abstraction.Services;
using CourseService.Infrastructure.Services.GrpcServices;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using static Shared.Protos.Auth.AuthService;

namespace CourseService.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddOptions();

        // Configure gRPC client for Auth service
        services.AddGrpcClient<AuthServiceClient>(o =>
        {
            var authServiceUrl = configuration["GrpcServices:AuthServiceUrl"] ?? "https://localhost:7001";
            o.Address = new Uri(authServiceUrl);
        })
        .ConfigurePrimaryHttpMessageHandler(() =>
        {
            var handler = new HttpClientHandler();
            handler.ServerCertificateCustomValidationCallback = 
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
            return handler;
        });

        services.AddScoped<IUserGrpcClient, UserGrpcClient>();
        services.AddScoped<ICourseGrpcClient, CourseGrpcClient>();
        services.AddScoped<IAuthGrpcClient, AuthGrpcClient>();

        return services;
    }
}
