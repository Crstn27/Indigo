using Indigo.Application.DTOs;
using Indigo.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Indigo.API.Controllers;

[ApiController]
[Route("api/usuarios")]
public class UsuariosController : ControllerBase
{
    private readonly IUsuarioService _service;

    public UsuariosController(IUsuarioService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _service.GetAllAsync());

    [HttpGet("{identificacion}")]
    public async Task<IActionResult> Get(string identificacion)
    {
            var u = await _service.GetByIdAsync(identificacion);
        if (u == null) return NotFound();
        return Ok(u);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] UsuarioDto dto)
    {
        var created = await _service.CreateAsync(dto);
        return CreatedAtAction(nameof(Get), new { identificacion = created.Identificacion }, created);
    }

    [HttpPut("{identificacion}")]
    public async Task<IActionResult> Update(string identificacion, [FromBody] UsuarioDto dto)
    {
        await _service.UpdateAsync(identificacion, dto);
        return NoContent();
    }

    [HttpDelete("{identificacion}")]
    public async Task<IActionResult> Delete(string identificacion)
    {
        await _service.DeleteAsync(identificacion);
        return NoContent();
    }
}
