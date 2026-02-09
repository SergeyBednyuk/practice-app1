using AutoMapper;
using DAL.Entities;
using practice_app1.BLL.DTOs;

namespace practice_app1.BLL.Mappers;

public class AuthorMappingProfile : Profile
{
    public AuthorMappingProfile()
    {
        CreateMap<AuthorDto, Author>().ReverseMap();
        CreateMap<CreateAuthorDto, Author>().ForMember(dest => dest.Name, opt => opt.MapFrom(x => x.AuthorName));
        CreateMap<UpdateAuthorDto, Author>().ForMember(dest => dest.Name, opt => opt.MapFrom(x => x.AuthorName));
    }
}