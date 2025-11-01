using CourseService.Domain.Abstraction.Services;
using Microsoft.Extensions.Logging;
using Shared.Abstractions.Constants;
using static Shared.Protos.User.UserService;

namespace CourseService.Infrastructure.Services.GrpcServices;

public class UserGrpcClient : IUserGrpcClient
{
    private readonly UserServiceClient _client;
    private readonly IAuthGrpcClient _authGrpcClient;
    private readonly ILogger<UserGrpcClient> _logger;

    public UserGrpcClient(
        UserServiceClient client,
        IAuthGrpcClient authGrpcClient,
        ILogger<UserGrpcClient> logger)
    {
        _client = client;
        _authGrpcClient = authGrpcClient;
        _logger = logger;
    }

    public async Task<bool> IsUserStudentAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking if user is student: {UserId}", userId);

            var role = await _authGrpcClient.GetUserRoleAsync(userId, cancellationToken);
            var isStudent = role == RoleConstants.Student;
            
            _logger.LogInformation("User {UserId} is student: {IsStudent}", userId, isStudent);

            return isStudent;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while checking if user is student: {UserId}", userId);
            return false;
        }
    }

    public async Task<bool> IsUserTeacherAsync(int userId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking if user is teacher: {UserId}", userId);

            var role = await _authGrpcClient.GetUserRoleAsync(userId, cancellationToken);
            var isTeacher = role == RoleConstants.Teacher;
            
            _logger.LogInformation("User {UserId} is teacher: {IsTeacher}", userId, isTeacher);

            return isTeacher;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while checking if user is teacher: {UserId}", userId);
            return false;
        }
    }

}
