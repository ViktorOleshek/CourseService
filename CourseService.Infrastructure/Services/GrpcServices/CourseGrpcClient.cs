using CourseService.Domain.Abstraction.Services;
using Grpc.Core;
using Microsoft.Extensions.Logging;
using Shared.Protos.Course;
using static Shared.Protos.Course.CourseService;

namespace CourseService.Infrastructure.Services.GrpcServices;

public class CourseGrpcClient : ICourseGrpcClient
{
    private readonly CourseServiceClient _client;
    private readonly ILogger<CourseGrpcClient> _logger;

    public CourseGrpcClient(
        CourseServiceClient client,
        ILogger<CourseGrpcClient> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<bool> IsStudentEnrolledInCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default)
    {
        try
        {
            _logger.LogInformation("Checking if student {StudentId} is enrolled in course {CourseId}", studentId, courseId);

            var request = new GetStudentIdsByCourseRequest { CourseId = courseId };
            var response = await _client.GetStudentIdsByCourseAsync(request, cancellationToken: cancellationToken);

            var isEnrolled = response.StudentIds.Contains(studentId);
            _logger.LogInformation("Student {StudentId} enrollment in course {CourseId}: {IsEnrolled}", studentId, courseId, isEnrolled);

            return isEnrolled;
        }
        catch (RpcException ex)
        {
            _logger.LogError(ex, "gRPC error while checking student enrollment: student {StudentId}, course {CourseId}", studentId, courseId);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unexpected error while checking student enrollment: student {StudentId}, course {CourseId}", studentId, courseId);
            return false;
        }
    }
}
