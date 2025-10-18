using CourseService.Domain.Abstraction.Repositories;
using CourseService.Persistence.Data;
using Microsoft.EntityFrameworkCore.Storage;

namespace CourseService.Persistence;
internal class UnitOfWork
    : IUnitOfWork
{
    private readonly CourseDbContext _dbContext;
    public ICourseRepository Courses { get; }

    private IDbContextTransaction? _currentTransaction;

    public UnitOfWork(
        CourseDbContext dbContext,
        ICourseRepository users)
    {
        _dbContext = dbContext;
        Courses = users;
    }

    public Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        => _dbContext.SaveChangesAsync(cancellationToken);

    public async Task BeginTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is not null)
            return;

        _currentTransaction = await _dbContext.Database.BeginTransactionAsync(cancellationToken);
    }

    public async Task CommitTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await _dbContext.SaveChangesAsync(cancellationToken);
            await _currentTransaction.CommitAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }

    public async Task RollbackTransactionAsync(CancellationToken cancellationToken = default)
    {
        if (_currentTransaction is null)
            return;

        try
        {
            await _currentTransaction.RollbackAsync(cancellationToken);
        }
        finally
        {
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }
    }
}
