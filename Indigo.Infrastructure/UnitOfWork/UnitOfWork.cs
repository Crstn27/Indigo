using Indigo.Application.Interfaces;
using Indigo.Domain.Entities;
using Indigo.Infrastructure.Persistence;
using Indigo.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Indigo.Infrastructure.UnitOfWork;

public class UnitOfWork : IUnitOfWork
{
    private readonly AppDbContext _context;

    public UnitOfWork(AppDbContext context)
    {
        _context = context;
        Usuarios = new GenericRepository<Usuario, string>(_context);
        Libros = new GenericRepository<Libro, Guid>(_context);
        Prestamos = new GenericRepository<Prestamo, int>(_context);
    }

    public IRepository<Usuario, string> Usuarios { get; }
    public IRepository<Libro, Guid> Libros { get; }
    public IRepository<Prestamo, int> Prestamos { get; }

    public async Task<int> SaveChangesAsync() => await _context.SaveChangesAsync();

    public async ValueTask DisposeAsync()
    {
        await _context.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
