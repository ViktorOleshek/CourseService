using CourseService.Domain.Abstraction.Repositories;
using CourseService.Domain.Abstraction.Services;
using CourseService.Domain.Entities;
using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.EnrollStudent;

public class EnrollStudentCommandHandler : IRequestHandler<EnrollStudentCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly IUserGrpcClient _userGrpcClient;

    public EnrollStudentCommandHandler(IUnitOfWork uow, IUserGrpcClient userGrpcClient)
    {
        _uow = uow;
        _userGrpcClient = userGrpcClient;
    }

    public async Task<Result> Handle(EnrollStudentCommand request, CancellationToken cancellationToken)
    {
        // Check if course exists
        var course = await _uow.Courses.GetByIdAsync(request.CourseId, cancellationToken);
        if (course is null)
            return Result.Fail("Course not found");

        // Check if user exists and is a student
        var userExists = await _userGrpcClient.UserExistsAsync(request.StudentId, cancellationToken);
        if (!userExists)
            return Result.Fail("Student not found");

        var isStudent = await _userGrpcClient.IsUserStudentAsync(request.StudentId, cancellationToken);
        if (!isStudent)
            return Result.Fail("User is not a student");

        // Check if already enrolled
        var existingEnrollment = await _uow.CourseEnrollments.GetByCourseAndStudentIdAsync(request.CourseId, request.StudentId, cancellationToken);
        if (existingEnrollment is not null)
            return Result.Fail("Student is already enrolled in this course");

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            var enrollment = new CourseEnrollment
            {
                CourseId = request.CourseId,
                StudentId = request.StudentId,
                EnrolledAt = DateTime.UtcNow
            };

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
