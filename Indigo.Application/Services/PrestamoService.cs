using AutoMapper;
using Indigo.Application.DTOs;
using Indigo.Application.Interfaces;
using Indigo.Domain.Entities;

namespace Indigo.Application.Services;

public class PrestamoService : IPrestamoService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public PrestamoService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<PrestamoDto> CreateAsync(Guid isbn, string identificacionUsuario)
    {
        if (identificacionUsuario.Length > 10) throw new ArgumentException("Identificacion demasiado larga");

        var libro = await _uow.Libros.GetAsync(isbn) ?? throw new KeyNotFoundException("Libro no encontrado");
        if (libro.CopiasDisponibles <= 0) throw new ArgumentException("No hay copias disponibles");

        var usuario = await _uow.Usuarios.GetAsync(identificacionUsuario) ?? throw new KeyNotFoundException("Usuario no encontrado");

        int diasPrestamo = usuario.TipoUsuarioId switch
        {
            1 => 10, // Afiliado
            2 => 8, // Empleado
            3 => 7, // Invitado
            _ => throw new ArgumentException("TipoUsuario inválido")
        };

        if (usuario.TipoUsuarioId ==3 ){
            var prestamosActivos = await _uow.Prestamos.ExistsAsync(p => p.IdentificacionUsuario == identificacionUsuario && p.Estado == "ACTIVO");
            if (prestamosActivos)
            {
                throw new ArgumentException("El usuario ya tiene un libro prestado");
            }
        }


        var prestamo = new Prestamo
        {
            ISBN = isbn,
            IdentificacionUsuario = identificacionUsuario,
            FechaPrestamo = DateOnly.FromDateTime(DateTime.UtcNow),
            FechaDevolucionMaxima = AddBusinessDays(DateOnly.FromDateTime(DateTime.UtcNow), diasPrestamo),
            Estado = "ACTIVO"
        };

        libro.CopiasDisponibles -= 1;
        _uow.Libros.Update(libro);
        await _uow.Prestamos.AddAsync(prestamo);
        await _uow.SaveChangesAsync();

        return _mapper.Map<PrestamoDto>(prestamo);
    }

    public async Task<PrestamoDto> DevolverAsync(int id)
    {
        var prestamo = await _uow.Prestamos.GetAsync(id) ?? throw new KeyNotFoundException("Prestamo no encontrado");
        if (prestamo.Estado == "DEVUELTO") throw new InvalidOperationException("Prestamo ya devuelto");

        var libro = await _uow.Libros.GetAsync(prestamo.ISBN) ?? throw new KeyNotFoundException("Libro no encontrado");
        libro.CopiasDisponibles += 1;
        prestamo.FechaDevolucion = DateOnly.FromDateTime(DateTime.UtcNow);
        prestamo.Estado = "DEVUELTO";

        _uow.Libros.Update(libro);
        _uow.Prestamos.Update(prestamo);
        await _uow.SaveChangesAsync();

        return _mapper.Map<PrestamoDto>(prestamo);
    }

    public async Task<IEnumerable<PrestamoDto>> GetAllAsync()
    {
        var list = await _uow.Prestamos.GetAllAsync();
        return _mapper.Map<IEnumerable<PrestamoDto>>(list);
    }

    public async Task<PrestamoDto?> GetByIdAsync(int id)
    {
        var p = await _uow.Prestamos.GetAsync(id);
        return p == null ? throw new ArgumentException("El préstamo no existe") : _mapper.Map<PrestamoDto>(p);
    }

    public static DateOnly AddBusinessDays(DateOnly date, int days)
{
    int addedDays = 0;

    while (addedDays < days)
    {
        date = date.AddDays(1);

        if (date.DayOfWeek != DayOfWeek.Saturday &&
            date.DayOfWeek != DayOfWeek.Sunday)
        {
            addedDays++;
        }
    }

    return date;
}

}
