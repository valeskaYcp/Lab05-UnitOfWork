using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_ValeskaCondori.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CursosController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    public CursosController(IUnitOfWork unitOfWork) => _unitOfWork = unitOfWork;

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var cursos = await _unitOfWork.Repository<Curso>().GetAllAsync();
        if (!cursos.Any())
            return NotFound(new { message = "No se encontraron cursos registrados." });

        return Ok(new
        {
            message = "Lista de cursos obtenida con éxito.",
            data = cursos
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var curso = await _unitOfWork.Repository<Curso>().GetByIdAsync(id);
        if (curso == null)
            return NotFound(new { message = $"No se encontró el curso con ID {id}." });

        return Ok(new
        {
            message = "Curso encontrado.",
            data = curso
        });
    }

    [HttpPost]
    public async Task<IActionResult> Create(Curso curso)
    {
        try
        {
            await _unitOfWork.Repository<Curso>().AddAsync(curso);
            await _unitOfWork.Complete();
            return CreatedAtAction(nameof(GetById), new { id = curso.IdCurso }, new
            {
                message = "Curso creado exitosamente.",
                data = curso
            });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error al crear el curso.", error = ex.Message });
        }
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, Curso curso)
    {
        if (id != curso.IdCurso)
            return BadRequest(new { message = "El ID de la URL no coincide con el del curso enviado." });

        try
        {
            _unitOfWork.Repository<Curso>().Update(curso);
            await _unitOfWork.Complete();
            return Ok(new { message = "Curso actualizado con éxito.", data = curso });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error al actualizar el curso.", error = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var curso = await _unitOfWork.Repository<Curso>().GetByIdAsync(id);
        if (curso == null)
            return NotFound(new { message = $"No se encontró el curso con ID {id}." });

        try
        {
            _unitOfWork.Repository<Curso>().Delete(curso);
            await _unitOfWork.Complete();
            return Ok(new { message = "Curso eliminado con éxito." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { message = "Error al eliminar el curso.", error = ex.Message });
        }
    }
}
