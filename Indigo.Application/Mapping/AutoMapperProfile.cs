using AutoMapper;
using Indigo.Application.DTOs;
using Indigo.Domain.Entities;

namespace Indigo.Application.Mapping;

public class AutoMapperProfile : Profile
{
    public AutoMapperProfile()
    {
        CreateMap<Usuario, UsuarioDto>().ReverseMap();
        CreateMap<Libro, LibroDto>().ReverseMap();
        CreateMap<Prestamo, PrestamoDto>().ReverseMap();
    }
}
