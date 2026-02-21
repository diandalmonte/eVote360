using AutoMapper;
using eVote360.Application.Dtos;
using eVote360.Domain.Entities.Usuarios;

public class DirigenteMappingProfile : Profile
{
    public DirigenteMappingProfile()
    {
        CreateMap<DirigentePolitico, DirigenteDto>()

            .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Nombre : string.Empty))
            .ForMember(dest => dest.Apellido, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.Apellido : string.Empty))
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Usuario != null ? src.Usuario.UserName : string.Empty))
            .ReverseMap()
            // Ignoramos las propiedades de navegación e Ids al hacer el reverse
            .ForMember(dest => dest.Usuario, opt => opt.Ignore())
            .ForMember(dest => dest.UsuarioId, opt => opt.Ignore());
    }
}
