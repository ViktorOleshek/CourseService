using AutoMapper;
using FluentResults;
using CourseService.Domain.Abstraction.Repositories;
using MediatR;

namespace CourseService.Application.Queries.GetCourseById;

public class GetCourseByIdQueryHandler : IRequestHandler<GetCourseByIdQuery, Result<CourseDto>>
{
    private readonly ICourseRepository _courses;
    private readonly ICourseEnrollmentRepository _enrollments;
    private readonly IMapper _mapper;

    public GetCourseByIdQueryHandler(ICourseRepository courses, ICourseEnrollmentRepository enrollments, IMapper mapper)
    {
        _courses = courses;
        _enrollments = enrollments;
        _mapper = mapper;
    }

    public async Task<Result<CourseDto>> Handle(GetCourseByIdQuery request, CancellationToken cancellationToken)
    {
        var course = await _courses.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
            return Result.Fail("Course not found");

        var enrollments = await _enrollments.GetByCourseIdAsync(request.Id, cancellationToken);
        var dto = _mapper.Map<CourseDto>(course);
        dto.StudentIds = enrollments.Select(e => e.StudentId).ToList();

        return Result.Ok(dto);
    }
}
