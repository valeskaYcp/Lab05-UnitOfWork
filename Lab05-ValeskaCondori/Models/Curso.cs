using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace Lab05_ValeskaCondori.Models;

public partial class Curso
{
    public int IdCurso { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public int Creditos { get; set; }
    
    //relacion con profesor
    public int IdProfesor { get; set; }  

    [JsonIgnore] 
    public virtual Profesore? Profesor { get; set; }


    public virtual ICollection<Asistencia> Asistencia { get; set; } = new List<Asistencia>();

    public virtual ICollection<Evaluacione> Evaluaciones { get; set; } = new List<Evaluacione>();

    public virtual ICollection<Materia> Materia { get; set; } = new List<Materia>();

    public virtual ICollection<Matricula> Matriculas { get; set; } = new List<Matricula>();
}
