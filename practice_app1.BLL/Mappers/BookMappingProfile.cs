using AutoMapper;
using DAL.Entities;
using practice_app1.BLL.DTOs;

namespace practice_app1.BLL.Mappers;

public class BookMappingProfile : Profile
{
    public BookMappingProfile()
    {
        CreateMap<BookDto, Book>().ReverseMap();
    }
}