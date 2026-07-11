using AutoMapper;
using WebApplication1.DTOs.Auth.Request;
using WebApplication1.DTOs.Course.Request;
using WebApplication1.DTOs.Course.Response;
using WebApplication1.DTOs.Department.Request;
using WebApplication1.DTOs.Department.Response;
using WebApplication1.DTOs.Instructor.Request;
using WebApplication1.DTOs.Instructor.Response;
using WebApplication1.DTOs.Student.Request;
using WebApplication1.DTOs.Student.Response;
using WebApplication1.DTOs.Topic.Request;
using WebApplication1.DTOs.Topic.Response;
using WebApplication1.Models;

namespace WebApplication1.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            // Student mappings
            CreateMap<CreateStudentRequest, Student>();
            CreateMap<UpdateStudentRequest, Student>();
            CreateMap<Student, StudentResponse>()
                .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Dept != null ? src.Dept.DeptName : null));

            // Instructor mappings
            CreateMap<CreateInstructorRequest, Instructor>();
            CreateMap<UpdateInstructorRequest, Instructor>();
            CreateMap<Instructor, InstructorResponse>()
                .ForMember(dest => dest.DeptName, opt => opt.MapFrom(src => src.Dept != null ? src.Dept.DeptName : null));

            // Course mappings
            CreateMap<CreateCourseRequest, Course>();
            CreateMap<UpdateCourseRequest, Course>();
            CreateMap<Course, CourseResponse>()
                .ForMember(dest => dest.TopName, opt => opt.MapFrom(src => src.Top != null ? src.Top.TopName : null))
                .ForMember(dest => dest.StudentCount, opt => opt.MapFrom(src => src.StudCourses != null ? src.StudCourses.Count : 0));

            // Department mappings
            CreateMap<CreateDepartmentRequest, Department>();
            CreateMap<UpdateDepartmentRequest, Department>();
            CreateMap<Department, DepartmentResponse>()
                .ForMember(dest => dest.DeptManagerName, opt => opt.MapFrom(src => src.DeptManagerNavigation != null ? src.DeptManagerNavigation.InsName : null));

            // Topic mappings
            CreateMap<CreateTopicRequest, Topic>();
            CreateMap<UpdateTopicRequest, Topic>();
            CreateMap<Topic, TopicResponse>();
        }
    }
}
