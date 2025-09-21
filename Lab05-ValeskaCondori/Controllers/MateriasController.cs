using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_ValeskaCondori.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MateriasController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;

    public MateriasController(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var materias = await _unitOfWork.Repository<Materia>().GetAllAsync();
        if (materias == null || !materias.Any())
        {
            return NotFound(new { success = false, message = "No se encontraron materias." });
        }

        return Ok(new { success = true, message = "Materias obtenidas correctamente.", data = materias });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> Get(int id)
    {
        var materia = await _unitOfWork.Repository<Materia>().GetByIdAsync(id);
        if (materia == null)
        {
            return NotFound(new { success = false, message = $"No se encontró la materia con ID {id}." });
        }

        return Ok(new { success = true, message = "Materia encontrada.", data = materia });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Materia materia)
    {
        try
        {
            await _unitOfWork.Repository<Materia>().AddAsync(materia);
            await _unitOfWork.Complete();

            return Ok(new
            {
                success = true,
                message = "Materia creada exitosamente.",
                data = materia
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al crear la materia: {ex.Message}" });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Materia materia)
    {
        if (id != materia.IdMateria)
        {
            return BadRequest(new { success = false, message = "El ID de la materia no coincide." });
        }

        try
        {
            _unitOfWork.Repository<Materia>().Update(materia);
            await _unitOfWork.Complete();

            return Ok(new { success = true, message = "Materia actualizada correctamente.", data = materia });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al actualizar la materia: {ex.Message}" });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var materia = await _unitOfWork.Repository<Materia>().GetByIdAsync(id);
        if (materia == null)
        {
            return NotFound(new { success = false, message = $"No se encontró la materia con ID {id}." });
        }

        try
        {
            _unitOfWork.Repository<Materia>().Delete(materia);
            await _unitOfWork.Complete();

            return Ok(new { success = true, message = "Materia eliminada correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al eliminar la materia: {ex.Message}" });
        }
    }
}
