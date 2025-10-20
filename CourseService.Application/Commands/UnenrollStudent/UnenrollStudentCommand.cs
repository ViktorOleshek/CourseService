using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.UnenrollStudent;

public record UnenrollStudentCommand(int CourseId, int StudentId) : IRequest<Result>;
