using CourseService.Api.Extensions;
using CourseService.Api.Grpc;
using CourseService.Api.Middleware;
using CourseService.Application.Extensions;
using CourseService.Infrastructure.Extensions;
using CourseService.Persistence.Extensions;
using CourseService.Persistence.Data;
using Shared.Protos.User;
using Shared.Protos.Auth;
using Microsoft.EntityFrameworkCore;
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

services.AddGrpc();
services.AddGrpcReflection();

// Add health checks
services.AddHealthChecks();

// Add gRPC client for UserService
services.AddGrpcClient<UserService.UserServiceClient>(options =>
{
    options.Address = new Uri(configuration["GrpcServices:UserServiceUrl"] ?? "https://users:7006");
    options.ChannelOptionsActions.Add(channelOptions =>
    {
        channelOptions.HttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };
    });
});

// Add gRPC client for AuthService
services.AddGrpcClient<AuthService.AuthServiceClient>(options =>
{
    options.Address = new Uri(configuration["GrpcServices:AuthServiceUrl"] ?? "https://auth:7001");
    options.ChannelOptionsActions.Add(channelOptions =>
    {
        channelOptions.HttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };
    });
});

// Add gRPC client for CourseService (for UserService to call back)
services.AddGrpcClient<Shared.Protos.Course.CourseService.CourseServiceClient>(options =>
{
    options.Address = new Uri(configuration["GrpcServices:CourseServiceUrl"] ?? "https://courses:7253");
    options.ChannelOptionsActions.Add(channelOptions =>
    {
        channelOptions.HttpHandler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = (message, cert, chain, errors) => true
        };
    });
});

services.AddPersistence(configuration)
        .AddInfrastructure(configuration)
        .AddApplication()
        .AddApi(configuration);

// Add OpenTelemetry
services.AddOpenTelemetry()
    .WithTracing(builder =>
    {
        builder
            .SetResourceBuilder(ResourceBuilder.CreateDefault()
                .AddService("CourseService", "1.0.0"))
            .AddAspNetCoreInstrumentation(options =>
            {
                options.RecordException = true;
                options.Filter = httpContext =>
                {
                    // Don't trace health checks
                    return !httpContext.Request.Path.Value?.Contains("/health") == true;
                };
            })
            .AddHttpClientInstrumentation()
            .AddGrpcClientInstrumentation()
            .AddSource("Grpc.AspNetCore.Server")
            .AddSource("Grpc.Net.Client")
            .AddEntityFrameworkCoreInstrumentation(options =>
            {
                options.SetDbStatementForText = true;
                options.SetDbStatementForStoredProcedure = true;
            })
            .AddOtlpExporter(options =>
            {
                options.Endpoint = new Uri(configuration["OTEL_EXPORTER_OTLP_ENDPOINT"] ?? "http://localhost:4317");
            });
    });

var app = builder.Build();

// Apply database migrations
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<CourseDbContext>();
    context.Database.Migrate();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapGrpcReflectionService();
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "CourseService API v1");
        c.RoutePrefix = string.Empty;
    });
}

// Only use HTTPS redirection in development
if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

// Apply exception handling middleware
app.UseExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGrpcService<CourseGrpcService>();

// Map health check endpoint
app.MapHealthChecks("/health");

app.Run();
