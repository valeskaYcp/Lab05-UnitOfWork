using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Lab05_ValeskaCondori.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstudiantesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;

        public EstudiantesController(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // GET: api/Estudiantes
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var estudiantes = await _unitOfWork.Repository<Estudiante>().GetAllAsync();
            return Ok(estudiantes);
        }

        // GET: api/Estudiantes/5
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var estudiante = await _unitOfWork.Repository<Estudiante>().GetByIdAsync(id);
            if (estudiante == null) return NotFound();
            return Ok(estudiante);
        }

        // POST: api/Estudiantes
        [HttpPost]
        public async Task<IActionResult> Create(Estudiante estudiante)
        {
            await _unitOfWork.Repository<Estudiante>().AddAsync(estudiante);
            await _unitOfWork.Complete();
            return CreatedAtAction(nameof(GetById), new { id = estudiante.IdEstudiante }, estudiante);
        }

        // PUT: api/Estudiantes/5
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Estudiante estudiante)
        {
            if (id != estudiante.IdEstudiante) return BadRequest();

            _unitOfWork.Repository<Estudiante>().Update(estudiante);
            await _unitOfWork.Complete();
            return NoContent();
        }

        // DELETE: api/Estudiantes/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var estudiante = await _unitOfWork.Repository<Estudiante>().GetByIdAsync(id);
            if (estudiante == null) return NotFound();

            _unitOfWork.Repository<Estudiante>().Delete(estudiante);
            await _unitOfWork.Complete();
            return NoContent();
        }
    }
}
