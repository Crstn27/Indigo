using Indigo.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Indigo.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<TipoUsuario> TipoUsuarios => Set<TipoUsuario>();
    public DbSet<Libro> Libros => Set<Libro>();
    public DbSet<Prestamo> Prestamos => Set<Prestamo>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Usuario>(eb =>
        {
            eb.HasKey(u => u.Identificacion);
            eb.HasIndex(u => u.Identificacion).IsUnique();
            eb.Property(u => u.Identificacion).HasMaxLength(10).IsRequired();
            eb.Property(u => u.Nombre).IsRequired();
        });
    }
}
