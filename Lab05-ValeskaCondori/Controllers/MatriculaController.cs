using Lab05_ValeskaCondori.Services;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_ValeskaCondori.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MatriculasController : ControllerBase
{
    private readonly MatriculaService _service;

    public MatriculasController(MatriculaService service)
    {
        _service = service;
    }

    // GET: api/matriculas
    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        try
        {
            var matriculas = await _service.ObtenerMatriculas();

            if (!matriculas.Any())
                return NotFound(new { success = false, message = "No se encontraron matrículas." });

            return Ok(new { success = true, message = "Matrículas obtenidas correctamente.", data = matriculas });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al obtener matrículas: {ex.Message}" });
        }
    }

    // POST: api/matriculas
    [HttpPost]
    public async Task<IActionResult> Create(int estudianteId, int cursoId, string semestre)
    {
        try
        {
            var result = await _service.MatricularEstudiante(estudianteId, cursoId, semestre);
            return Ok(new { success = true, message = "Matrícula creada correctamente.", data = result });
        }
        catch (Exception ex)
        {
            return BadRequest(new { success = false, message = $"Error al crear matrícula: {ex.Message}" });
        }
    }
}