using Indigo.Domain.Entities;

namespace Indigo.Application.Interfaces;

public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<Usuario, string> Usuarios { get; }
    IRepository<Libro, Guid> Libros { get; }
    IRepository<Prestamo, int> Prestamos { get; }

    Task<int> SaveChangesAsync();
}
