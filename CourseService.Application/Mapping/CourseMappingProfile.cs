using AutoMapper;
using CourseService.Application.Commands.AddCourse;
using CourseService.Application.Queries.GetCourseById;
using CourseService.Domain.Entities;

namespace CourseService.Application.Mapping;

public class CourseMappingProfile : Profile
{
    public CourseMappingProfile()
    {
        CreateMap<AddCourseCommand, Course>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.StudentIds, opt => opt.Ignore());
    }
}
