using CourseService.Api.Models;
using CourseService.Application.Commands.AddCourse;
using CourseService.Application.Commands.DeleteCourse;
using CourseService.Application.Commands.EnrollStudent;
using CourseService.Application.Commands.UnenrollStudent;
using CourseService.Application.Commands.UpdateCourse;
using CourseService.Application.Queries.GetAllCourses;
using CourseService.Application.Queries.GetCourseById;
using CourseService.Application.Queries.GetStudentIdsByCourse;
using CourseService.Application.Queries.IsTeacherAssignedToCourse;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CourseService.Api.Controllers;

[ApiController]
[Route("api/courses")]
public class CourseController : ControllerBase
{
    private readonly IMediator _mediator;

    public CourseController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpGet]
    [Authorize]
    public async Task<ActionResult<List<CourseDto>>> GetAll(CancellationToken ct)
    {
        var result = await _mediator.Send(new GetAllCoursesQuery(), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return Ok(result.Value);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult<int>> Add([FromBody] AddCourseRequest req, CancellationToken ct)
    {
        var userRole = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "";
        var result = await _mediator.Send(new AddCourseCommand(
            req.Name,
            req.Description,
            req.TeacherUserId,
            req.StudentIds,
            req.StartDate,
            req.EndDate,
            userRole
        ), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return Ok(result.Value);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> Update([FromRoute] int id, [FromBody] UpdateCourseRequest req, CancellationToken ct)
    {
        var userRole = User.FindFirst("http://schemas.microsoft.com/ws/2008/06/identity/claims/role")?.Value ?? "";
        var result = await _mediator.Send(new UpdateCourseCommand(
            id,
            req.NewName,
            req.Description,
            req.TeacherUserId,
            req.StudentIds,
            req.StartDate,
            req.EndDate,
            userRole
        ), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return NoContent();
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Teacher")]
    public async Task<ActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new DeleteCourseCommand(id), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return NoContent();
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CourseDto>> GetById([FromRoute] int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetCourseByIdQuery(id), ct);
        if (result.IsFailed)
            return NotFound(result.Errors.First().Message);

        return Ok(result.Value);
    }

    [HttpGet("{id}/students")]
    public async Task<ActionResult<IReadOnlyList<int>>> GetStudentIds([FromRoute] int id, CancellationToken ct)
    {
        var result = await _mediator.Send(new GetStudentIdsByCourseQuery(id), ct);
        if (result.IsFailed)
            return NotFound(result.Errors.First().Message);

        return Ok(result.Value);
    }

    [HttpPost("{courseId}/enroll/{studentId}")]
    public async Task<ActionResult> EnrollStudent([FromRoute] int courseId, [FromRoute] int studentId, CancellationToken ct)
    {
        var result = await _mediator.Send(new EnrollStudentCommand(courseId, studentId), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return Ok();
    }

    [HttpDelete("{courseId}/unenroll/{studentId}")]
    public async Task<ActionResult> UnenrollStudent([FromRoute] int courseId, [FromRoute] int studentId, CancellationToken ct)
    {
        var result = await _mediator.Send(new UnenrollStudentCommand(courseId, studentId), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return Ok();
    }

    [HttpGet("{courseId}/is-teacher-assigned")]
    public async Task<ActionResult<bool>> IsTeacherAssigned(
        [FromRoute] int courseId,
        [FromQuery] int teacherUserId,
        CancellationToken ct)
    {
        var result = await _mediator.Send(new IsTeacherAssignedToCourseQuery(teacherUserId, courseId), ct);
        if (result.IsFailed)
            return BadRequest(result.Errors.First().Message);

        return Ok(result.Value);
    }
}
