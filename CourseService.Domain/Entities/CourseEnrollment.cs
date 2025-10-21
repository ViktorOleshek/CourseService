namespace CourseService.Domain.Entities;

public class CourseEnrollment : BaseEntity<int>
{
    public int CourseId { get; set; }
    public Course Course { get; set; } = default!;
    public int StudentId { get; set; }
    public DateTime EnrolledAt { get; set; } = DateTime.UtcNow;
}
