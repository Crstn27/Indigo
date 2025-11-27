using Indigo.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Indigo.API.Controllers;

[ApiController]
[Route("api/prestamos")]
public class PrestamosController : ControllerBase
{
    private readonly IPrestamoService _service;

    public PrestamosController(IPrestamoService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var p = await _service.GetByIdAsync(id);
        if (p == null) return NotFound();
        return Ok(p);
    }

    public record CreatePrestamoRequest(Guid ISBN, string IdentificacionUsuario);

    [HttpPost]
    [ProducesResponseType(typeof(ArgumentException), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Create([FromBody] CreatePrestamoRequest req)
    {
        var created = await _service.CreateAsync(req.ISBN, req.IdentificacionUsuario);
        return CreatedAtAction(nameof(Get), new { id = created.PrestamoId }, created);
    }

    [HttpPatch("{id}/devolver")]
    public async Task<IActionResult> Devolver(int id)
    {
        var res = await _service.DevolverAsync(id);
        return Ok(res);
    }
}
