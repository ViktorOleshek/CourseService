using CourseService.Application.Queries.GetCourseById;
using CourseService.Application.Queries.GetStudentIdsByCourse;
using CourseService.Application.Queries.IsTeacherAssignedToCourse;
using Grpc.Core;
using MediatR;
using Shared.Protos.Course;
using static Shared.Protos.Course.CourseService;

namespace CourseService.Api.Grpc;

public class CourseGrpcService : CourseServiceBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CourseGrpcService> _logger;

    public CourseGrpcService(
        IMediator mediator,
        ILogger<CourseGrpcService> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    public override async Task<IsTeacherAssignedToCourseResponse> IsTeacherAssignedToCourse(
        IsTeacherAssignedToCourseRequest request,
        ServerCallContext context)
    {
        try
        {
            _logger.LogInformation(
                "gRPC IsTeacherAssignedToCourse: teacher {TeacherId}, course {CourseId}",
                request.TeacherId,
                request.CourseId);

            var result = await _mediator.Send(
                new IsTeacherAssignedToCourseQuery(request.TeacherId, request.CourseId),
                context.CancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning(
                    "Failed to check teacher assignment: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Message)));

                return new IsTeacherAssignedToCourseResponse { IsAssigned = false };
            }

            return new IsTeacherAssignedToCourseResponse { IsAssigned = result.Value };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in gRPC IsTeacherAssignedToCourse");
            return new IsTeacherAssignedToCourseResponse { IsAssigned = false };
        }
    }

    public override async Task<GetStudentIdsByCourseResponse> GetStudentIdsByCourse(
        GetStudentIdsByCourseRequest request,
        ServerCallContext context)
    {
        try
        {
            _logger.LogInformation(
                "gRPC GetStudentIdsByCourse: course {CourseId}",
                request.CourseId);

            var result = await _mediator.Send(
                new GetStudentIdsByCourseQuery(request.CourseId),
                context.CancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning(
                    "Failed to get student IDs: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Message)));

                return new GetStudentIdsByCourseResponse();
            }

            var response = new GetStudentIdsByCourseResponse();
            response.StudentIds.AddRange(result.Value);

            return response;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in gRPC GetStudentIdsByCourse");
            return new GetStudentIdsByCourseResponse();
        }
    }

    public override async Task<CourseResponse> GetCourseById(
        GetCourseByIdRequest request,
        ServerCallContext context)
    {
        try
        {
            _logger.LogInformation(
                "gRPC GetCourseById: course {CourseId}",
                request.CourseId);

            var result = await _mediator.Send(
                new GetCourseByIdQuery(request.CourseId),
                context.CancellationToken);

            if (result.IsFailed)
            {
                _logger.LogWarning(
                    "Failed to get course: {Errors}",
                    string.Join(", ", result.Errors.Select(e => e.Message)));

                return new CourseResponse();
            }

            var course = result.Value;
            return new CourseResponse
            {
                Id = course.Id,
                Name = course.Name
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in gRPC GetCourseById");
            return new CourseResponse();
        }
    }
}
