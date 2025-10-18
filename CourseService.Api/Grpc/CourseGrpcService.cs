using MediatR;
using static Shared.Protos.Course.CourseService;

namespace CourseService.Api.Grpc;

public class CourseGrpcService
    : CourseServiceBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<CourseGrpcService> _logger;

    public CourseGrpcService(
        IMediator mediator,
        ILogger<CourseGrpcService> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }


}
