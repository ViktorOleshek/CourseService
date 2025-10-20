using FluentResults;
using MediatR;

namespace CourseService.Application.Queries.IsTeacherAssignedToCourse;

public record IsTeacherAssignedToCourseQuery(int TeacherUserId, int CourseId) : IRequest<Result<bool>>;
