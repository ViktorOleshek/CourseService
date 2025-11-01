using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.UpdateCourse;

public record UpdateCourseCommand(
    int Id,
    string? NewName,
    string? Description,
    int? TeacherUserId,
    List<int>? StudentIds,
    DateTime? StartDate,
    DateTime? EndDate,
    string UserRole
) : IRequest<Result>;
