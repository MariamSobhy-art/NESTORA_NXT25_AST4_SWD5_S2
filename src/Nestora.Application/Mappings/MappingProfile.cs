using AutoMapper;
using Nestora.Application.DTOs.Auth;
using Nestora.Application.DTOs.User;
using Nestora.Application.DTOs.Property;
using Nestora.Application.DTOs.Subscription;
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

        // Phase 2 Mappings
        CreateMap<PropertyCategory, PropertyCategoryDto>();
        CreateMap<PropertyType, PropertyTypeDto>();
        CreateMap<PropertyImage, PropertyImageDto>();
        CreateMap<StudentHousingBed, StudentHousingBedDto>();
        CreateMap<CreateStudentHousingBedDto, StudentHousingBed>();

        CreateMap<SubscriptionPackage, SubscriptionPackageDto>();
        CreateMap<UserSubscription, UserSubscriptionDto>()
            .ForMember(dest => dest.PackageName, opt => opt.MapFrom(src => src.SubscriptionPackage.Name));

        CreateMap<CreateListingDto, PropertyListing>()
            .ForMember(dest => dest.Beds, opt => opt.MapFrom(src => src.Beds))
            .ForMember(dest => dest.Images, opt => opt.Ignore());

        CreateMap<UpdateListingDto, PropertyListing>()
            .ForMember(dest => dest.Beds, opt => opt.MapFrom(src => src.Beds))
            .ForMember(dest => dest.Images, opt => opt.Ignore());

        CreateMap<PropertyListing, PropertyListingDto>()
            .ForMember(dest => dest.OwnerName, opt => opt.MapFrom(src => $"{src.Owner.FirstName} {src.Owner.LastName}"))
            .ForMember(dest => dest.OwnerPhoneNumber, opt => opt.MapFrom(src => src.Owner.PhoneNumber))
            .ForMember(dest => dest.OwnerProfileImageUrl, opt => opt.MapFrom(src => src.Owner.ProfileImageUrl))
            .ForMember(dest => dest.PropertyCategoryName, opt => opt.MapFrom(src => src.PropertyCategory.Name))
            .ForMember(dest => dest.PropertyTypeName, opt => opt.MapFrom(src => src.PropertyType.Name));
    }
}
