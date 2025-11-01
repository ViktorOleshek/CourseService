using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.AddCourse;

public record AddCourseCommand(
    string Name,
    string? Description,
    int TeacherUserId,
    List<int> StudentIds,
    DateTime? StartDate,
    DateTime? EndDate,
    string UserRole
) : IRequest<Result<int>>;
