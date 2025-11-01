using CourseService.Api.Extensions;
using CourseService.Api.Grpc;
using CourseService.Api.Middleware;
using CourseService.Application.Extensions;
using CourseService.Infrastructure.Extensions;
using CourseService.Persistence.Extensions;
using Shared.Protos.User;
using Shared.Protos.Auth;

var builder = WebApplication.CreateBuilder(args);
var services = builder.Services;
var configuration = builder.Configuration;

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

services.AddGrpc();
services.AddGrpcReflection();

// Add gRPC client for UserService
services.AddGrpcClient<UserService.UserServiceClient>(options =>
{
    options.Address = new Uri("https://localhost:7006"); // UserService HTTPS port
});

// Add gRPC client for AuthService
services.AddGrpcClient<AuthService.AuthServiceClient>(options =>
{
    options.Address = new Uri("https://localhost:7001"); // AuthService HTTPS port
});

// Add gRPC client for CourseService (for UserService to call back)
services.AddGrpcClient<Shared.Protos.Course.CourseService.CourseServiceClient>(options =>
{
    options.Address = new Uri("https://localhost:7253"); // CourseService HTTPS port
});

services.AddPersistence(configuration)
        .AddInfrastructure(configuration)
        .AddApplication()
        .AddApi(configuration);

var app = builder.Build();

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

app.UseHttpsRedirection();

// Apply exception handling middleware
app.UseExceptionHandling();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.MapGrpcService<CourseGrpcService>();

app.Run();
