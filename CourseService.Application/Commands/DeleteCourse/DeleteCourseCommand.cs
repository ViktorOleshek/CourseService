using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.DeleteCourse;

public record DeleteCourseCommand(int Id) : IRequest<Result>;
