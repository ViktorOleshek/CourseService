using CourseService.Domain.Abstraction.Repositories;
using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.DeleteCourse;

public class DeleteCourseCommandHandler : IRequestHandler<DeleteCourseCommand, Result>
{
    private readonly IUnitOfWork _uow;

    public DeleteCourseCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result> Handle(DeleteCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _uow.Courses.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
        {
            return Result.Fail("Course not found");
        }

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            // First, delete all course enrollments
            var enrollments = await _uow.CourseEnrollments.GetByCourseIdAsync(request.Id, cancellationToken);
            foreach (var enrollment in enrollments)
            {
                _uow.CourseEnrollments.Delete(enrollment);
            }

            // Then delete the course itself
            _uow.Courses.Delete(course);
            await _uow.SaveChangesAsync(cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to delete course: {ex.Message}");
        }

        return Result.Ok();
    }
}
