using Indigo.Application.DTOs;
using Indigo.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Indigo.API.Controllers;

[ApiController]
[Route("api/libros")]
public class LibrosController : ControllerBase
{
    private readonly ILibroService _service;

    public LibrosController(ILibroService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{isbn}")]
    public async Task<IActionResult> Get(Guid isbn)
    {
        var l = await _service.GetByIdAsync(isbn);
        if (l == null) return NotFound();
        return Ok(l);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] LibroDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { isbn = created.ISBN }, created);
    }

    [HttpPut("{isbn}")]
    public async Task<IActionResult> Update(Guid isbn, [FromBody] LibroDto dto)
    {
        await _service.UpdateAsync(isbn, dto);
        return NoContent();
    }

    [HttpDelete("{isbn}")]
    public async Task<IActionResult> Delete(Guid isbn)
    {
        await _service.DeleteAsync(isbn);
        return NoContent();
    }
}
