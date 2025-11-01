using CourseService.Domain.Abstraction.Repositories;
using CourseService.Domain.Abstraction.Services;
using CourseService.Domain.Entities;
using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.UpdateCourse;

public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Result>
{
    private readonly IUnitOfWork _uow;
    private readonly IUserGrpcClient _userGrpcClient;

    public UpdateCourseCommandHandler(IUnitOfWork uow, IUserGrpcClient userGrpcClient)
    {
        _uow = uow;
        _userGrpcClient = userGrpcClient;
    }

    public async Task<Result> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _uow.Courses.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
        {
            return Result.Fail("Course not found");
        }

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            if (request.NewName != null)
                course.Name = request.NewName;
            if (request.Description != null)
                course.Description = request.Description;
            if (request.TeacherUserId.HasValue)
            {
                course.TeacherUserId = request.TeacherUserId.Value;
            }

            if (request.StudentIds != null)
            {
                // Validate all students exist and are students
                foreach (var studentId in request.StudentIds)
                {
                    var isStudent = await _userGrpcClient.IsUserStudentAsync(studentId, cancellationToken);
                    if (!isStudent)
                        return Result.Fail($"User {studentId} is not a student");
                }

                // Remove existing enrollments
                var existingEnrollments = await _uow.CourseEnrollments.GetByCourseIdAsync(request.Id, cancellationToken);
                foreach (var enrollment in existingEnrollments)
                {
                    _uow.CourseEnrollments.Delete(enrollment);
                }

                // Add new enrollments
                foreach (var studentId in request.StudentIds)
                {
                    var enrollment = new CourseEnrollment
                    {
                        CourseId = request.Id,
                        StudentId = studentId,
                        EnrolledAt = DateTime.UtcNow
                    };
                    await _uow.CourseEnrollments.AddAsync(enrollment, cancellationToken);
                }
            }

            if (request.StartDate.HasValue)
            {
                var startDate = request.StartDate.Value;
                course.StartDate = startDate.Kind != DateTimeKind.Utc ? startDate.ToUniversalTime() : startDate;
            }
            if (request.EndDate.HasValue)
            {
                var endDate = request.EndDate.Value;
                course.EndDate = endDate.Kind != DateTimeKind.Utc ? endDate.ToUniversalTime() : endDate;
            }

            _uow.Courses.Update(course);
            await _uow.SaveChangesAsync(cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to update course: {ex.Message}");
        }

        return Result.Ok();
    }
}
