using CourseService.Domain.Entities;

namespace CourseService.Domain.Abstraction.Repositories;

public interface ICourseEnrollmentRepository : IRepository<CourseEnrollment>
{
    Task<IReadOnlyList<CourseEnrollment>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<CourseEnrollment>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default);
    Task<CourseEnrollment?> GetByCourseAndStudentIdAsync(int courseId, int studentId, CancellationToken cancellationToken = default);
}
