using Indigo.Application.DTOs;

namespace Indigo.Application.Services;

public interface IPrestamoService
{
    Task<IEnumerable<PrestamoDto>> GetAllAsync();
    Task<PrestamoDto?> GetByIdAsync(int id);
    Task<PrestamoDto> CreateAsync(Guid isbn, string identificacionUsuario);
    Task<PrestamoDto> DevolverAsync(int id);
}
