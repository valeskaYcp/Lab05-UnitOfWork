using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_ValeskaCondori.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProfesorController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public ProfesorController(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var profesores = await _unitOfWork.Repository<Profesore>().GetAllAsync();
        if (!profesores.Any())
            return NotFound(new { message = "No se encontraron profesores registrados." });

        return Ok(new
        {
            message = "Lista de profesores obtenida con éxito.",
            data = profesores
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var prof = await _unitOfWork.Repository<Profesore>().GetByIdAsync(id);
        if (prof == null)
            return NotFound(new { message = $"No se encontró el profesor con ID {id}." });

        return Ok(new
        {
            message = "Profesor encontrado.",
            data = prof
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Profesore prof)
    {
        try
        {
            await _unitOfWork.Repository<Profesore>().AddAsync(prof);
            await _unitOfWork.Complete();
            return CreatedAtAction(nameof(GetById), new { id = prof.IdProfesor }, new
            {
                message = "Profesor creado exitosamente.",
                data = prof
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error al crear el profesor.", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Profesore prof)
    {
        if (id != prof.IdProfesor)
            return BadRequest(new { message = "El ID de la URL no coincide con el del profesor enviado." });

        try
        {
            _unitOfWork.Repository<Profesore>().Update(prof);
            await _unitOfWork.Complete();
            return Ok(new { message = "Profesor actualizado con éxito.", data = prof });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error al actualizar el profesor.", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var prof = await _unitOfWork.Repository<Profesore>().GetByIdAsync(id);
        if (prof == null)
            return NotFound(new { message = $"No se encontró el profesor con ID {id}." });

        try
        {
            _unitOfWork.Repository<Profesore>().Delete(prof);
            await _unitOfWork.Complete();
            return Ok(new { message = "Profesor eliminado con éxito." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error al eliminar el profesor.", error = ex.Message });
        }
    }
}
