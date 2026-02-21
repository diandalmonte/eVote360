using AutoMapper;
using eVote360.Application.Dtos;
using eVote360.Domain.Entities;

public class CiudadanoMappingProfile : Profile
{
    public CiudadanoMappingProfile()
    {
        CreateMap<Ciudadano, CiudadanoDto>()
            .ReverseMap();
    }
}
