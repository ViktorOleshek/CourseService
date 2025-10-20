namespace CourseService.Api.Models;

public class UpdateCourseRequest
{
    public string? NewName { get; set; }
    public string? Description { get; set; }
    public int? TeacherUserId { get; set; }
    public List<int>? StudentIds { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
}
