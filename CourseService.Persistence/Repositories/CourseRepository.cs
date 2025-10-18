using CourseService.Domain.Abstraction.Repositories;
using CourseService.Domain.Entities;
using CourseService.Persistence.Data;

namespace CourseService.Persistence.Repositories;

public class CourseRepository
    : BaseRepository<Course>, ICourseRepository
{
    public CourseRepository(CourseDbContext db)
        : base(db) { }

}
