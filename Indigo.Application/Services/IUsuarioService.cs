using Indigo.Application.DTOs;

namespace Indigo.Application.Services;

public interface IUsuarioService
{
    Task<IEnumerable<UsuarioDto>> GetAllAsync();
    Task<UsuarioDto?> GetByIdAsync(string id);
    Task<UsuarioDto> CreateAsync(UsuarioDto dto);
    Task UpdateAsync(string id, UsuarioDto dto);
    Task DeleteAsync(string id);
}
