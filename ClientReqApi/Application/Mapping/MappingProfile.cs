using AutoMapper;
using ClientReqApi.Application.DTOs;
using ClientReqApi.Domain;

namespace ClientReqApi.Application.Mapping;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Request, RequestDto>()
        .ForMember(d => d.Priority, o => o.MapFrom(s => s.Priority.ToString()));

        CreateMap<CreateRequestDto, Request>()
        .ForMember(d => d.Priority, o => o.MapFrom(s => Enum.Parse<Priority>(s.Priority, true)));
        
        CreateMap<UpdateRequestDto, Request>()
        .ForMember(d => d.Priority, o => o.MapFrom(s => Enum.Parse<Priority>(s.Priority, true)));
    }
}