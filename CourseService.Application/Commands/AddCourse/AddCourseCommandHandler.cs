using AutoMapper;
using CourseService.Domain.Abstraction.Repositories;
using CourseService.Domain.Abstraction.Services;
using CourseService.Domain.Entities;
using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.AddCourse;

public class AddCourseCommandHandler : IRequestHandler<AddCourseCommand, Result<int>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;
    private readonly IUserGrpcClient _userGrpcClient;

    public AddCourseCommandHandler(IUnitOfWork uow, IMapper mapper, IUserGrpcClient userGrpcClient)
    {
        _uow = uow;
        _mapper = mapper;
        _userGrpcClient = userGrpcClient;
    }

    public async Task<Result<int>> Handle(AddCourseCommand request, CancellationToken cancellationToken)
    {
        // Validate teacher exists and is a teacher
        var teacherExists = await _userGrpcClient.UserExistsAsync(request.TeacherUserId, cancellationToken);
        if (!teacherExists)
            return Result.Fail("Teacher not found");

        var isTeacher = await _userGrpcClient.IsUserTeacherAsync(request.TeacherUserId, cancellationToken);
        if (!isTeacher)
            return Result.Fail("User is not a teacher");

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

        var course = _mapper.Map<Course>(request);

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            await _uow.Courses.AddAsync(course, cancellationToken);

            // Add enrollments for students
            foreach (var studentId in request.StudentIds)
            {
                var enrollment = new CourseEnrollment
                {
                    CourseId = course.Id,
                    StudentId = studentId,
                    EnrolledAt = DateTime.UtcNow
                };
                await _uow.CourseEnrollments.AddAsync(enrollment, cancellationToken);
            }

            await _uow.SaveChangesAsync(cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to add course: {ex.Message}");
        }

        return Result.Ok(course.Id);
    }
}
