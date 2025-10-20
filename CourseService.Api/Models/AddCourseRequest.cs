namespace CourseService.Api.Models;

public class AddCourseRequest
{
    public string Name { get; set; } = default!;
    public string? Description { get; set; }
    public int TeacherUserId { get; set; }
    public List<int> StudentIds { get; set; } = new();
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
