namespace CourseService.Domain.Abstraction.Services;

public interface ICourseGrpcClient
{
    Task<bool> IsStudentEnrolledInCourseAsync(int studentId, int courseId, CancellationToken cancellationToken = default);
}
