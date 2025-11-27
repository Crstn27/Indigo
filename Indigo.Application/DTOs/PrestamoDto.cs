namespace Indigo.Application.DTOs;

public record PrestamoDto(int PrestamoId, Guid ISBN, string IdentificacionUsuario, DateOnly FechaPrestamo, DateOnly FechaDevolucionMaxima, DateOnly? FechaDevolucion, string Estado);
