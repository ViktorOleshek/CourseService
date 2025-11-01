using FluentResults;
using MediatR;
using CourseService.Application.Queries.GetCourseById;
using CourseService.Domain.Abstraction.Repositories;

namespace CourseService.Application.Queries.GetAllCourses;

public class GetAllCoursesQueryHandler : IRequestHandler<GetAllCoursesQuery, Result<List<CourseDto>>>
{
    private readonly IUnitOfWork _uow;

    public GetAllCoursesQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result<List<CourseDto>>> Handle(GetAllCoursesQuery request, CancellationToken cancellationToken)
    {
        var courses = await _uow.Courses.GetAllAsync(cancellationToken);
        var courseDtos = new List<CourseDto>();
        
        foreach (var course in courses)
        {
            var enrollments = await _uow.CourseEnrollments.GetByCourseIdAsync(course.Id, cancellationToken);
            var studentIds = enrollments.Select(e => e.StudentId).ToList();
            
            courseDtos.Add(new CourseDto
            {
                Id = course.Id,
                Name = course.Name,
                Description = course.Description,
                TeacherUserId = course.TeacherUserId,
                StudentIds = studentIds,
                StartDate = course.StartDate,
                EndDate = course.EndDate,
                CreatedAt = course.CreatedAt,
            });
        }
        
        return Result.Ok(courseDtos);
    }
}
