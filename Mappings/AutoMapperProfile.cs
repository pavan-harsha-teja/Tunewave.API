using AutoMapper;
using Tunewave.API.DTOs;
using Tunewave.API.Models;

namespace Tunewave.API.Mappings;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<InviteRequestViewModel, InviteRequest>()
            .ForMember(dest => dest.PanCardFilePath, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.AdminWhatsappStatus, opt => opt.Ignore()); // ✅ ignore for now

        CreateMap<InviteRequest, InviteResponseDto>()
            .ForMember(dest => dest.AdminWhatsappStatus, opt => opt.MapFrom(src => src.AdminWhatsappStatus));

        CreateMap<UserDto, User>();
    }
}
