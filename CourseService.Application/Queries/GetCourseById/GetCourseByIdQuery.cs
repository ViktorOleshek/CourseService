using FluentResults;
using MediatR;

namespace CourseService.Application.Queries.GetCourseById;

public record GetCourseByIdQuery(int Id) : IRequest<Result<CourseDto>>;
