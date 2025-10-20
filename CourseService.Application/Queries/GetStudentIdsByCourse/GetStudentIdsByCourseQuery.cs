using FluentResults;
using MediatR;

namespace CourseService.Application.Queries.GetStudentIdsByCourse;

public record GetStudentIdsByCourseQuery(int CourseId) : IRequest<Result<IReadOnlyList<int>>>;
