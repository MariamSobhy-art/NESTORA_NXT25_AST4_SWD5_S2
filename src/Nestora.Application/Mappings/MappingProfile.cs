using AutoMapper;
using Nestora.Application.DTOs.Auth;
using Nestora.Application.DTOs.User;
using Nestora.Domain.Entities;

namespace Nestora.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<RegisterDto, ApplicationUser>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email));

        CreateMap<ApplicationUser, AuthResponseDto>()
            .ForMember(dest => dest.UserId, opt => opt.MapFrom(src => src.Id));

        CreateMap<ApplicationUser, UserProfileDto>()
            .ForMember(dest => dest.Roles, opt => opt.Ignore());

        CreateMap<UpdateProfileDto, ApplicationUser>()
            .ForAllMembers(opts => opts.Condition((src, dest, srcMember) => srcMember != null));
    }
}
