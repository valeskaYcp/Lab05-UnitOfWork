using Lab05_ValeskaCondori.Models;
using Lab05_ValeskaCondori.Repositories.Interfaces;

namespace Lab05_ValeskaCondori.Services;

public class MatriculaService
{
    private readonly IUnitOfWork _unitOfWork;

    public MatriculaService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    // Crear matrícula
    public async Task<object> MatricularEstudiante(int estudianteId, int cursoId, string semestre)
    {
        // 1. Validar estudiante
        var estudiante = await _unitOfWork.Repository<Estudiante>().GetByIdAsync(estudianteId);
        if (estudiante == null) throw new Exception("❌ Estudiante no encontrado");

        // 2. Validar curso
        var curso = await _unitOfWork.Repository<Curso>().GetByIdAsync(cursoId);
        if (curso == null) throw new Exception("❌ Curso no encontrado");

        // 3. Validar profesor asignado al curso
        if (curso.IdProfesor == 0) throw new Exception("❌ El curso no tiene un profesor asignado");

        var profesor = await _unitOfWork.Repository<Profesore>().GetByIdAsync(curso.IdProfesor);
        if (profesor == null) throw new Exception("❌ Profesor no encontrado");

        // 4. Validar si ya está matriculado en este curso
        var matriculasExistentes = await _unitOfWork.Repository<Matricula>().GetAllAsync();
        if (matriculasExistentes.Any(m => m.IdEstudiante == estudianteId && m.IdCurso == cursoId))
            throw new Exception("⚠️ El estudiante ya está matriculado en este curso");

        // 5. Crear nueva matrícula
        var matricula = new Matricula
        {
            IdEstudiante = estudianteId,
            IdCurso = cursoId,
            Semestre = semestre
        };

        await _unitOfWork.Repository<Matricula>().AddAsync(matricula);
        await _unitOfWork.Complete();

        // 6. Retornar datos combinados
        return new
        {
            Mensaje = "✅ Matrícula realizada con éxito",
            Matricula = matricula,
            Estudiante = estudiante,
            Curso = curso,
            Profesor = profesor
        };
    }

    // Obtener todas las matrículas
    public async Task<IEnumerable<object>> ObtenerMatriculas()
    {
        var matriculas = await _unitOfWork.Repository<Matricula>().GetAllAsync();

        if (matriculas == null || !matriculas.Any())
            return new List<object>();

        var resultado = matriculas.Select(m => new
        {
            Matricula = m,
            Estudiante = m.IdEstudianteNavigation,
            Curso = m.IdCursoNavigation
        }).ToList();

        return resultado;
    }
}
