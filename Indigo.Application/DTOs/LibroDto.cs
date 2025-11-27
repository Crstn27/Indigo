namespace Indigo.Application.DTOs;

public record LibroDto(Guid ISBN, string Titulo, string Autor, int CopiasDisponibles);
