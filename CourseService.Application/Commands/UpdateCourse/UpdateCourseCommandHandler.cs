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

            // Update only provided fields
            if (request.NewName != null)
                course.Name = request.NewName;
            if (request.Description != null)
                course.Description = request.Description;
            if (request.TeacherUserId.HasValue)
            {
                // Validate teacher exists and is a teacher
                var teacherExists = await _userGrpcClient.UserExistsAsync(request.TeacherUserId.Value, cancellationToken);
                if (!teacherExists)
                    return Result.Fail("Teacher not found");

                var isTeacher = await _userGrpcClient.IsUserTeacherAsync(request.TeacherUserId.Value, cancellationToken);
                if (!isTeacher)
                    return Result.Fail("User is not a teacher");

                course.TeacherUserId = request.TeacherUserId.Value;
            }

            if (request.StudentIds != null)
            {
                // Validate all students exist and are students
                foreach (var studentId in request.StudentIds)
                {
                    var studentExists = await _userGrpcClient.UserExistsAsync(studentId, cancellationToken);
                    if (!studentExists)
                        return Result.Fail($"Student {studentId} not found");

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
                course.StartDate = request.StartDate.Value;
            if (request.EndDate.HasValue)
                course.EndDate = request.EndDate.Value;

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
