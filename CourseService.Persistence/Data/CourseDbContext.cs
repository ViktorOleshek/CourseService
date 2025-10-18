using CourseService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CourseService.Persistence.Data;

public class CourseDbContext
    : DbContext
{
    public CourseDbContext(DbContextOptions<CourseDbContext> options)
        : base(options) { }

    public DbSet<Course> Courses => Set<Course>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CourseDbContext).Assembly);
    }
}
