using Indigo.Application.DTOs;

namespace Indigo.Application.Services;

public interface ILibroService
{
    Task<IEnumerable<LibroDto>> GetAllAsync();
    Task<LibroDto?> GetByIdAsync(Guid isbn);
    Task<LibroDto> CreateAsync(LibroDto dto);
    Task UpdateAsync(Guid isbn, LibroDto dto);
    Task DeleteAsync(Guid isbn);
}
