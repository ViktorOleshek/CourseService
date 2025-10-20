using FluentResults;
using CourseService.Domain.Abstraction.Repositories;
using MediatR;

namespace CourseService.Application.Queries.IsTeacherAssignedToCourse;

public class IsTeacherAssignedToCourseQueryHandler : IRequestHandler<IsTeacherAssignedToCourseQuery, Result<bool>>
{
    private readonly ICourseRepository _courses;

    public IsTeacherAssignedToCourseQueryHandler(ICourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<Result<bool>> Handle(IsTeacherAssignedToCourseQuery request, CancellationToken cancellationToken)
    {
        var course = await _courses.GetByIdAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result.Fail("Course not found");

        var isAssigned = course.TeacherUserId == request.TeacherUserId;
        return Result.Ok(isAssigned);
    }
}
