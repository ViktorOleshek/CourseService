using FluentResults;
using CourseService.Domain.Abstraction.Repositories;
using MediatR;

namespace CourseService.Application.Queries.GetStudentIdsByCourse;

public class GetStudentIdsByCourseQueryHandler : IRequestHandler<GetStudentIdsByCourseQuery, Result<IReadOnlyList<int>>>
{
    private readonly ICourseRepository _courses;

    public GetStudentIdsByCourseQueryHandler(ICourseRepository courses)
    {
        _courses = courses;
    }

    public async Task<Result<IReadOnlyList<int>>> Handle(GetStudentIdsByCourseQuery request, CancellationToken cancellationToken)
    {
        var course = await _courses.GetByIdAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result.Fail("Course not found");

        return Result.Ok<IReadOnlyList<int>>(course.StudentIds.AsReadOnly());
    }
}
