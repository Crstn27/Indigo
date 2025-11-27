using System.ComponentModel.DataAnnotations;

namespace Indigo.Domain.Entities;

public class Libro
{
    [Key]
    public Guid ISBN { get; set; }

    public string Titulo { get; set; } = null!;

    public string Autor { get; set; } = null!;

    public int CopiasDisponibles { get; set; }

    public ICollection<Prestamo>? Prestamos { get; set; }
}
