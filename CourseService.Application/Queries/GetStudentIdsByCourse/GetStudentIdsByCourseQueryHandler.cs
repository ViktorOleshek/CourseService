using FluentResults;
using CourseService.Domain.Abstraction.Repositories;
using MediatR;

namespace CourseService.Application.Queries.GetStudentIdsByCourse;

public class GetStudentIdsByCourseQueryHandler : IRequestHandler<GetStudentIdsByCourseQuery, Result<IReadOnlyList<int>>>
{
    private readonly ICourseEnrollmentRepository _enrollments;

    public GetStudentIdsByCourseQueryHandler(ICourseEnrollmentRepository enrollments)
    {
        _enrollments = enrollments;
    }

    public async Task<Result<IReadOnlyList<int>>> Handle(GetStudentIdsByCourseQuery request, CancellationToken cancellationToken)
    {
        var enrollments = await _enrollments.GetByCourseIdAsync(request.CourseId, cancellationToken);
        if (!enrollments.Any())
            return Result.Fail("Course not found");

        var studentIds = enrollments.Select(e => e.StudentId).ToList();
        return Result.Ok<IReadOnlyList<int>>(studentIds.AsReadOnly());
    }
}
