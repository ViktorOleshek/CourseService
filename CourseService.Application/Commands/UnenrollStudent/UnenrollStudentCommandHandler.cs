using CourseService.Domain.Abstraction.Repositories;
using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.UnenrollStudent;

public class UnenrollStudentCommandHandler : IRequestHandler<UnenrollStudentCommand, Result>
{
    private readonly IUnitOfWork _uow;

    public UnenrollStudentCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result> Handle(UnenrollStudentCommand request, CancellationToken cancellationToken)
    {
        var enrollment = await _uow.CourseEnrollments.GetByCourseAndStudentIdAsync(request.CourseId, request.StudentId, cancellationToken);
        if (enrollment is null)
            return Result.Fail("Student is not enrolled in this course");

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            _uow.CourseEnrollments.Delete(enrollment);
            await _uow.SaveChangesAsync(cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to unenroll student: {ex.Message}");
        }

        return Result.Ok();
    }
}
