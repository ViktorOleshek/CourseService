using CourseService.Domain.Abstraction.Repositories;
using CourseService.Domain.Entities;
using CourseService.Persistence.Data;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Persistence.Repositories;

public class CourseEnrollmentRepository : BaseRepository<CourseEnrollment>, ICourseEnrollmentRepository
{
    public CourseEnrollmentRepository(CourseDbContext db) : base(db) { }

    public async Task<IReadOnlyList<CourseEnrollment>> GetByCourseIdAsync(int courseId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(x => x.Student)
            .Where(x => x.CourseId == courseId)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<CourseEnrollment>> GetByStudentIdAsync(int studentId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .Include(x => x.Course)
            .Where(x => x.StudentId == studentId)
            .ToListAsync(cancellationToken);
    }

    public async Task<CourseEnrollment?> GetByCourseAndStudentIdAsync(int courseId, int studentId, CancellationToken cancellationToken = default)
    {
        return await DbSet
            .FirstOrDefaultAsync(x => x.CourseId == courseId && x.StudentId == studentId, cancellationToken);
    }
}
