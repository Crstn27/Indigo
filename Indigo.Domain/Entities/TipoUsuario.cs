using System.ComponentModel.DataAnnotations;

namespace Indigo.Domain.Entities;

public class TipoUsuario
{
    [Key]
    public byte TipoUsuarioId { get; set; }

    public string Descripcion { get; set; } = null!;

    public ICollection<Usuario>? Usuarios { get; set; }
}
