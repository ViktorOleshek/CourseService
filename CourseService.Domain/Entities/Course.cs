namespace CourseService.Domain.Entities;

public class Course : BaseEntity<int>
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int TeacherUserId { get; set; }
    public List<int> StudentIds { get; set; } = new();
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
