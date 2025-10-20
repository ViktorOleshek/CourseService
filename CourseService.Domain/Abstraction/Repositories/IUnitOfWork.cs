namespace CourseService.Domain.Abstraction.Repositories;

public interface IUnitOfWork
{
    ICourseRepository Courses { get; }
    ICourseEnrollmentRepository CourseEnrollments { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    Task BeginTransactionAsync(CancellationToken cancellationToken = default);
    Task CommitTransactionAsync(CancellationToken cancellationToken = default);
    Task RollbackTransactionAsync(CancellationToken cancellationToken = default);
}
