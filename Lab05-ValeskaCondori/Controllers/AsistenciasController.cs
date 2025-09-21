using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_ValeskaCondori.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AsistenciasController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public AsistenciasController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var asistencias = await _unitOfWork.Repository<Asistencia>().GetAllAsync();
        if (asistencias == null || !asistencias.Any())
        {
            return NotFound(new { success = false, message = "No se encontraron asistencias." });
        }

        return Ok(new { success = true, message = "Asistencias obtenidas correctamente.", data = asistencias });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var asistencia = await _unitOfWork.Repository<Asistencia>().GetByIdAsync(id);
        if (asistencia == null)
        {
            return NotFound(new { success = false, message = $"No se encontró la asistencia con ID {id}." });
        }

        return Ok(new { success = true, message = "Asistencia encontrada.", data = asistencia });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Asistencia asistencia)
    {
        try
        {
            await _unitOfWork.Repository<Asistencia>().AddAsync(asistencia);
            await _unitOfWork.Complete();

            return Ok(new { success = true, message = "Asistencia registrada correctamente.", data = asistencia });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al registrar la asistencia: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Asistencia asistencia)
    {
        if (id != asistencia.IdAsistencia)
        {
            return BadRequest(new { success = false, message = "El ID de la asistencia no coincide." });
        }

        try
        {
            _unitOfWork.Repository<Asistencia>().Update(asistencia);
            await _unitOfWork.Complete();

            return Ok(new { success = true, message = "Asistencia actualizada correctamente.", data = asistencia });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al actualizar la asistencia: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var asistencia = await _unitOfWork.Repository<Asistencia>().GetByIdAsync(id);
        if (asistencia == null)
        {
            return NotFound(new { success = false, message = $"No se encontró la asistencia con ID {id}." });
        }

        try
        {
            _unitOfWork.Repository<Asistencia>().Delete(asistencia);
            await _unitOfWork.Complete();

            return Ok(new { success = true, message = "Asistencia eliminada correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al eliminar la asistencia: {ex.Message}" });
        }
    }
}
