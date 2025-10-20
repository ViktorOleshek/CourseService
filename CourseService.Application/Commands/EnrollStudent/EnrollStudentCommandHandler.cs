using CourseService.Domain.Abstraction.Repositories;
using CourseService.Domain.Entities;
using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.EnrollStudent;

public class EnrollStudentCommandHandler : IRequestHandler<EnrollStudentCommand, Result>
{
    private readonly IUnitOfWork _uow;

    public EnrollStudentCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
    {
        var course = await _uow.Courses.GetByIdAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result.Fail("Course not found");

        var existingEnrollment = await _uow.CourseEnrollments.GetByCourseAndStudentIdAsync(request.CourseId, request.StudentId, cancellationToken);
        if (existingEnrollment is not null)
            return Result.Fail("Student is already enrolled in this course");

        var enrollment = new CourseEnrollment
        {
            CourseId = request.CourseId,
            StudentId = request.StudentId,
            EnrolledAt = DateTime.UtcNow
        };

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);


            await _uow.CourseEnrollments.AddAsync(enrollment, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to enroll student: {ex.Message}");
        }

        return Result.Ok();
    }
}
