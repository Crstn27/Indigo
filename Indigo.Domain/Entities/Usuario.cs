using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Indigo.Domain.Entities;

public class Usuario
{
    [Key]
    [MaxLength(10)]
    public string Identificacion { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    [ForeignKey(nameof(TipoUsuario))]
    public byte TipoUsuarioId { get; set; }

    public TipoUsuario? TipoUsuario { get; set; }

    public ICollection<Prestamo>? Prestamos { get; set; }
}
