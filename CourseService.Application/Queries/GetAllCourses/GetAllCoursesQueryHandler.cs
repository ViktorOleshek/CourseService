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
        var courseDtos = courses.Select(c => new CourseDto
        {
            Id = c.Id,
            Name = c.Name,
            Description = c.Description,
            TeacherUserId = c.TeacherUserId,
            StudentIds = c.StudentIds?.ToList() ?? new(),
            StartDate = c.StartDate,
            EndDate = c.EndDate,
            CreatedAt = c.CreatedAt,
        }).ToList();
        
        return Result.Ok(courseDtos);
    }
}
