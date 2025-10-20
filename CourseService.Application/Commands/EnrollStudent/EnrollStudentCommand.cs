using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.EnrollStudent;

public record EnrollStudentCommand(int CourseId, int StudentId) : IRequest<Result>;
