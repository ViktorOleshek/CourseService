namespace CourseService.Domain.Abstraction.Services;

public interface IUserGrpcClient
{
    Task<bool> IsUserStudentAsync(int userId, CancellationToken cancellationToken = default);
    Task<bool> IsUserTeacherAsync(int userId, CancellationToken cancellationToken = default);
}
