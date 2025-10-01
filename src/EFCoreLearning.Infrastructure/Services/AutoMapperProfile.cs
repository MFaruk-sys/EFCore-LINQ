using AutoMapper;
using EFCoreLearning.Core.DTOs;
using EFCoreLearning.Core.Entities;

namespace EFCoreLearning.Infrastructure.Services;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<User, UserDto>();
        CreateMap<UserProfile, UserProfileDto>();
        
        CreateMap<Course, CourseDto>()
            .ForMember(dest => dest.EnrolledStudentsCount, 
                opt => opt.MapFrom(src => src.EnrolledStudents.Count));
            
        CreateMap<Order, OrderSummaryDto>()
            .ForMember(dest => dest.Username,
                opt => opt.MapFrom(src => src.User.Username))
            .ForMember(dest => dest.ItemCount,
                opt => opt.MapFrom(src => src.OrderItems.Count));
    }
}