using AutoMapper;
using FluentResults;
using CourseService.Domain.Abstraction.Repositories;
using CourseService.Domain.Entities;
using MediatR;

namespace CourseService.Application.Commands.AddCourse;

public class AddCourseCommandHandler : IRequestHandler<AddCourseCommand, Result<int>>
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public AddCourseCommandHandler(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<Result<int>> Handle(AddCourseCommand request, CancellationToken cancellationToken)
    {
        var course = _mapper.Map<Course>(request);

        try
        {
            await _uow.BeginTransactionAsync(cancellationToken);

            await _uow.Courses.AddAsync(course, cancellationToken);
            await _uow.SaveChangesAsync(cancellationToken);

            await _uow.CommitTransactionAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync(cancellationToken);
            return Result.Fail($"Failed to add course: {ex.Message}");
        }

        return Result.Ok(course.Id);
    }
}
