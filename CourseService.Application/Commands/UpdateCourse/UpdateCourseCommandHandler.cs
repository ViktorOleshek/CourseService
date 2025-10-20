using CourseService.Domain.Abstraction.Repositories;
using FluentResults;
using MediatR;

namespace CourseService.Application.Commands.UpdateCourse;

public class UpdateCourseCommandHandler : IRequestHandler<UpdateCourseCommand, Result>
{
    private readonly IUnitOfWork _uow;

    public UpdateCourseCommandHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<Result> Handle(UpdateCourseCommand request, CancellationToken cancellationToken)
    {
        var course = await _uow.Courses.GetByIdAsync(request.Id, cancellationToken);
        if (course is null)
        {
            return Result.Fail("Course not found");
        }

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            course.Name = request.NewName;
            _uow.Courses.Update(course);
            await _uow.SaveChangesAsync(cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to update course: {ex.Message}");
        }

        return Result.Ok();
    }
}
