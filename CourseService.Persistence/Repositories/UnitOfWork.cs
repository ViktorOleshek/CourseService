using CourseService.Domain.Abstraction.Repositories;
using CourseService.Persistence.Data;

namespace CourseService.Persistence.Repositories;

public class UnitOfWork : IUnitOfWork
{
    private readonly CourseDbContext _context;

    public UnitOfWork(CourseDbContext context)
    {
        _context = context;
        Courses = new CourseRepository(context);
        CourseEnrollments = new CourseEnrollmentRepository(context);
    }

    public ICourseRepository Courses { get; private set; }
    public ICourseEnrollmentRepository CourseEnrollments { get; private set; }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        return await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.CommitTransactionAsync(cancellationToken);
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        await _context.Database.RollbackTransactionAsync(cancellationToken);
    }
}
