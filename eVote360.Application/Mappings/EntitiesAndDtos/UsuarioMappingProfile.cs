using AutoMapper;
using eVote360.Application.Dtos.Usuario;
using eVote360.Domain.Common.Enums;
using eVote360.Domain.Entities.Usuarios;

public class UsuarioMappingProfile : Profile
{
    public UsuarioMappingProfile()
    {
        CreateMap<CrearUsuarioDto, UsuarioBase>()
            .ForMember(dest => dest.HashedPassword, opt => opt.MapFrom(src => src.Password))
            // Cast a Enum
            .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => (int)src.Rol))
            .ReverseMap()
            .ForMember(dest => dest.Password, opt => opt.Ignore())
            .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => (RolUsuario)src.Rol));


        CreateMap<UsuarioBase, UsuarioDto>()
            .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => (RolUsuario)src.Rol))
            .ReverseMap()
            .ForMember(dest => dest.HashedPassword, opt => opt.Ignore())
            .ForMember(dest => dest.Rol, opt => opt.MapFrom(src => (int)src.Rol));


        CreateMap<LoginDto, UsuarioBase>()
            .ForMember(dest => dest.HashedPassword, opt => opt.MapFrom(src => src.Password))
            .ForMember(dest => dest.Nombre, opt => opt.Ignore())
            .ForMember(dest => dest.Apellido, opt => opt.Ignore())
            .ForMember(dest => dest.Email, opt => opt.Ignore())
            .ForMember(dest => dest.Rol, opt => opt.Ignore())
            .ReverseMap()
            .ForMember(dest => dest.Password, opt => opt.Ignore());
    }
}
