using CourseService.Domain.Abstraction.Services;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Shared.Protos.User;
using static Shared.Protos.User.UserService;

namespace CourseService.Infrastructure.Services.GrpcServices;

public class UserGrpcClient : IUserGrpcClient
{
    private readonly UserServiceClient _client;
    private readonly ILogger<UserGrpcClient> _logger;

    public UserGrpcClient(
        UserServiceClient client,
        ILogger<UserGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<bool> UserExistsAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking if user exists: {UserId}", userId);

            var request = new GetUserByIdRequest { UserId = userId };
            var response = await _client.GetUserByIdAsync(request, cancellationToken: cancellationToken);

            _logger.LogInformation("User exists: {UserId}", userId);
            return response != null;
        }
        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
        {
            _logger.LogWarning("User not found: {UserId}", userId);
            return false;
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error while checking if user exists: {UserId}", userId);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while checking if user exists: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> IsUserStudentAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking if user is student: {UserId}", userId);

            var request = new GetUserByIdRequest { UserId = userId };
            var response = await _client.GetUserByIdAsync(request, cancellationToken: cancellationToken);

            if (response == null)
                return false;

            var isStudent = response.Role.ToLower() == "student";
            _logger.LogInformation("User {UserId} is student: {IsStudent}", userId, isStudent);

            return isStudent;
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error while checking if user is student: {UserId}", userId);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while checking if user is student: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> IsUserTeacherAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking if user is teacher: {UserId}", userId);

            var request = new GetUserByIdRequest { UserId = userId };
            var response = await _client.GetUserByIdAsync(request, cancellationToken: cancellationToken);

            if (response == null)
                return false;

            var isTeacher = response.Role.ToLower() == "teacher";
            _logger.LogInformation("User {UserId} is teacher: {IsTeacher}", userId, isTeacher);

            return isTeacher;
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error while checking if user is teacher: {UserId}", userId);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while checking if user is teacher: {UserId}", userId);
            return false;
        }
    }
}
