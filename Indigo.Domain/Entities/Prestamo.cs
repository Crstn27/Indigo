using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Indigo.Domain.Entities;

public class Prestamo
{
    [Key]
    public int PrestamoId { get; set; }

    [ForeignKey(nameof(Libro))]
    public Guid ISBN { get; set; }

    public Libro? Libro { get; set; }

    [ForeignKey(nameof(Usuario))]
    [MaxLength(10)]
    public string IdentificacionUsuario { get; set; } = null!;

    public Usuario? Usuario { get; set; }

    public DateOnly FechaPrestamo { get; set; }

    public DateOnly FechaDevolucionMaxima { get; set; }

    public DateOnly? FechaDevolucion { get; set; }

    public string Estado { get; set; } = "ACTIVO";
}
