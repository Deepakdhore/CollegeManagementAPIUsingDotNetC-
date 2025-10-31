using AutoMapper;
using CollegeManagementAPI.Dto;
using CollegeManagementAPI.Models;

namespace CollegeManagementAPI.AutoMappers
{
    public class MappingProfile:Profile
    {
        public MappingProfile() 
        {
            CreateMap<CourseDto, Course>();
            CreateMap<Course, CourseDto>();
            CreateMap<ResultDto, Result>();
            CreateMap<Result, ResultDto>();
        

        }
    }
}
