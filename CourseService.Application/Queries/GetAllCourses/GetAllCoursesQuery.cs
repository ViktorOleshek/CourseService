using FluentResults;
using MediatR;
using CourseService.Application.Queries.GetCourseById;

namespace CourseService.Application.Queries.GetAllCourses;

public record GetAllCoursesQuery : IRequest<Result<List<CourseDto>>>;
