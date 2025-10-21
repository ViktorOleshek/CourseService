using Microsoft.OpenApi.Models;

namespace CourseService.Api.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApi(this IServiceCollection services)
    {
        AddSwagger(services);

        return services;
    }

    private static IServiceCollection AddSwagger(this IServiceCollection services)
    {
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo
            {
                Title = "CourseService API",
                Version = "v1",
                Description = "API for managing courses",
                Contact = new OpenApiContact
                {
                    Name = "CourseService Team",
                    Email = "support@gradeservice.com"
                }
            });
        });

        return services;
    }
}
