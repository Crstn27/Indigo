using AutoMapper;
using Indigo.Application.DTOs;
using Indigo.Application.Interfaces;
using Indigo.Domain.Entities;

namespace Indigo.Application.Services;

public class UsuarioService : IUsuarioService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public UsuarioService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<UsuarioDto> CreateAsync(UsuarioDto dto)
    {
        if (dto.TipoUsuarioId < 1 || dto.TipoUsuarioId > 3)
            throw new ArgumentException("TipoUsuario inválido");

        if (dto.Identificacion.Length > 10)
            throw new ArgumentException("Identificacion demasiado larga");

        // Prevent duplicate identificacion
        var exists = await _uow.Usuarios.ExistsAsync(u => u.Identificacion == dto.Identificacion);
        if (exists) throw new ArgumentException("Identificacion ya existe");

        var entity = _mapper.Map<Usuario>(dto);
        await _uow.Usuarios.AddAsync(entity);
        await _uow.SaveChangesAsync();
        return _mapper.Map<UsuarioDto>(entity);
    }

    public async Task DeleteAsync(string identificacion)
    {
        var existing = await _uow.Usuarios.GetAsync(identificacion);
        if (existing == null) throw new KeyNotFoundException("Usuario no encontrado");
        _uow.Usuarios.Remove(existing);
        await _uow.SaveChangesAsync();
    }

    public async Task<IEnumerable<UsuarioDto>> GetAllAsync()
    {
        var list = await _uow.Usuarios.GetAllAsync();
        return _mapper.Map<IEnumerable<UsuarioDto>>(list);
    }

    public async Task<UsuarioDto?> GetByIdAsync(string identificacion)
    {
        var u = await _uow.Usuarios.GetAsync(identificacion);
        return u == null ? null : _mapper.Map<UsuarioDto>(u);
    }

    public async Task UpdateAsync(string identificacion, UsuarioDto dto)
    {
        var existing = await _uow.Usuarios.GetAsync(identificacion);
        if (existing == null) throw new KeyNotFoundException("Usuario no encontrado");
        existing.Nombre = dto.Nombre;
        existing.TipoUsuarioId = dto.TipoUsuarioId;
        _uow.Usuarios.Update(existing);
        await _uow.SaveChangesAsync();
    }
}
