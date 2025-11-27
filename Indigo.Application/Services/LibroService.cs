using AutoMapper;
using Indigo.Application.DTOs;
using Indigo.Application.Interfaces;
using Indigo.Domain.Entities;

namespace Indigo.Application.Services;

public class LibroService : ILibroService
{
    private readonly IUnitOfWork _uow;
    private readonly IMapper _mapper;

    public LibroService(IUnitOfWork uow, IMapper mapper)
    {
        _uow = uow;
        _mapper = mapper;
    }

    public async Task<LibroDto> CreateAsync(LibroDto dto)
    {
        var entity = _mapper.Map<Libro>(dto);
        await _uow.Libros.AddAsync(entity);
        await _uow.SaveChangesAsync();
        return _mapper.Map<LibroDto>(entity);
    }

    public async Task DeleteAsync(Guid isbn)
    {
        var existing = await _uow.Libros.GetAsync(isbn);
        if (existing == null) throw new KeyNotFoundException("Libro no encontrado");
        _uow.Libros.Remove(existing);
        await _uow.SaveChangesAsync();
    }

    public async Task<IEnumerable<LibroDto>> GetAllAsync()
    {
        var list = await _uow.Libros.GetAllAsync();
        return _mapper.Map<IEnumerable<LibroDto>>(list);
    }

    public async Task<LibroDto?> GetByIdAsync(Guid isbn)
    {
        var l = await _uow.Libros.GetAsync(isbn);
        return l == null ? null : _mapper.Map<LibroDto>(l);
    }

    public async Task UpdateAsync(Guid isbn, LibroDto dto)
    {
        var existing = await _uow.Libros.GetAsync(isbn);
        if (existing == null) throw new KeyNotFoundException("Libro no encontrado");
        existing.Titulo = dto.Titulo;
        existing.Autor = dto.Autor;
        existing.CopiasDisponibles = dto.CopiasDisponibles;
        _uow.Libros.Update(existing);
        await _uow.SaveChangesAsync();
    }
}
